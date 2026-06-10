using Effects;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Linq;
using MoreMountains.Feedbacks;
using MoreMountains.FeedbacksForThirdParty;

public partial class PlayerStatus : DefensiveEntity
{
    public event Action OnPowerUpdate;
    public event Action OnFuelUpdate;

    public event Action<ItemStack, GameObject, Collider2D> OnPlayerHit;

    private float _baseCounter;
    private float _fuelCounter;
    private float _powerSupplyCounter;

    public int Power;
    public int Fuel;

    public int MaximumFuel;
    public int MaximumPower;

    public float ConsumeTimePerFuel;
    public float SupplyTimePerPower;
    public float BaseConsumeTimePerPower;

    //經濟相關
    public int Money;
    public List<SellingPost> Posts = new();

    public List<MissionInstance> Missions = new ();
    public List<(StatsModifier modifier, object source)> StatsModifiers = new();

    //Feedback
    public GameObject OnHitFeedback;
    void Start()
    {
        RecalculateStats();
        RecalculateStatus();
        RecalculateDefenseStats();

        Power = MaximumPower;
        Fuel = MaximumFuel;

        GetComponent<EffectableEntity>().OnEffectsChange += RecalculateStats;
        GetComponent<PlayerInventory>().EquipmentStorage.OnStorageChange += RecalculateStats;
        GetComponent<PlayerInventory>().ContainerStorage.OnStorageChange += RecalculateStats;

        GetComponent<EffectableEntity>().OnEffectsChange += RecalculateStatus;
        GetComponent<PlayerInventory>().EquipmentStorage.OnStorageChange += RecalculateStatus;
        GetComponent<PlayerInventory>().ContainerStorage.OnStorageChange += RecalculateStatus;

        GetComponent<PlayerInventory>().EquipmentStorage.OnStorageChange += RecalculateDefenseStats;

        OnDead += OnPlayerDead;
        OnAttacked += HittedVibration;
    }
    public void FixedUpdate()
    {
        ConsumeBasePower();
        ReactorCalculate();
        TickSellingPost();
        TickMissions();
    }
    public void ReactorCalculate()
    {
        _fuelCounter += Time.fixedDeltaTime;
        _powerSupplyCounter += Time.fixedDeltaTime;

        if (_fuelCounter > ConsumeTimePerFuel)
        {
            UpdateFuel(-1);
            _fuelCounter = 0;
        }
        if (_powerSupplyCounter > SupplyTimePerPower)
        {
            UpdatePower(1);
            _powerSupplyCounter = 0;
        }
    }
    public void ConsumeBasePower()
    {
        _baseCounter += Time.fixedDeltaTime;

        var IsRun = GetComponent<PlayerActionEntity>().IsRunning();
        var IsStalk = GetComponent<PlayerActionEntity>().IsStalking();
        if (_baseCounter > BaseConsumeTimePerPower * (IsRun || IsStalk ? 0.25 : 1))
        {
            UpdatePower(-1);
            _baseCounter = 0;
        }
    }
    public bool UpdatePowerIfEnough(int Amount) //回傳電量是否足夠
    {
        var compiler = GetComponent<PlayerCellularCompiler>();
        if (compiler.ExtraPower > Amount)
        {
            compiler.ExtraPower -= Amount;
        }
        else
        {
            var status = GetComponent<PlayerStatus>();
            if (status.Power > Amount)
            {
                status.UpdatePower(Amount);
            }
            else
            {
                return false;
            }
        }
        return true;
    }
    public void UpdatePower(int vaule)
    {
        Power += vaule;
        if (Power < 0) Power = 0;
        if (Power > MaximumPower) Power = MaximumPower;
        OnPowerUpdate?.Invoke();
    }
    public void UpdateFuel(int vaule)
    {
        Fuel += vaule;
        if (Fuel < 0) Fuel = 0;
        if (Fuel > MaximumFuel) Fuel = MaximumFuel;
        OnFuelUpdate?.Invoke();
    }
    public void RecalculateStatus()
    {
        float BasePowerConsumeRate = 1;

        /*
         * Equipment影響
         */

        var bodystack = GetComponent<PlayerInventory>().Body;
        var body = bodystack?.definition as Body;

        float FuelConsumeRate = body?.GetFuelConsumeRate(bodystack) ?? 0 + GetComponent<PlayerInventory>().GetFuelConsumeModifier();
        float PowerGenerateRate = body?.GetPowerGenerateRate(bodystack) ?? 0 + GetComponent<PlayerInventory>().GetPowerConsumeModifier();


        MaximumFuel = body?.GetMaxFuel(bodystack) ?? MaximumFuel;
        MaximumPower = body?.GetMaxPower(bodystack) ?? MaximumPower;

        /*
         * Effect影響
         */

        var effects = GetComponent<EffectableEntity>().EffectList;
        foreach (var effect in effects)
        {
            if (effect.effect is StatusModifyEffect sme)
            {
                PowerGenerateRate += sme.PowerGenerateSpeedModify;
                FuelConsumeRate += sme.FuelConsumeSpeedModify;
                BasePowerConsumeRate += sme.PowerConsumeSpeedModify;
            }
        }

        ConsumeTimePerFuel = 1.0f / FuelConsumeRate;
        SupplyTimePerPower = 1.0f / PowerGenerateRate;
        BaseConsumeTimePerPower = 1.0f / BasePowerConsumeRate;
    }
    public void AddNewSellingPost(ItemStack stack, int price, float percentage)
    {
        var random = Random.Range(15f, 30f);
        var time = percentage switch {
            > 0.2f => random + Mathf.Max(30f ,price - stack.definition.MarketPrice),
            > -0.2f => random + percentage * 50,
            _ => 0f,
        };
        Posts.Add(new SellingPost(time, stack, price));
    }
    public void TickSellingPost()
    {
        foreach (var post in Posts)
        {
            post.Time -= Time.fixedDeltaTime;
        }

        foreach (var post in Posts.Where(x => x.Time <= 0f))
        {
            Debug.Log(post.Stack.definition);
            if (post.Stack.definition.MarketPrice != -1) PlayerHUD.Instance.NotificationSoldItem(post.Stack.definition.GetUnlocalizedNameKey(), post.Price.ToString());
            else PlayerHUD.Instance.NotificationTGSoldItem(post.Stack.definition.GetUnlocalizedNameKey(), post.Price.ToString());
            Money += post.Price;
        }
        Posts.RemoveAll(x => x.Time <= 0f);
    }
    public void TickMissions()
    {
        foreach (var mission in Missions)
        {
            //mission.TimeLeft -= Time.fixedDeltaTime;
        }
        Posts.RemoveAll(x => x.Time <= 0f);
    }
    public void OnPlayerDead()
    {

    }
    public void AddModifier(StatsModifier modifier, object source)
    {
        StatsModifiers.Add((modifier, source));
    }
    public void RemoveModifier(StatsModifier modifier)
    {
        StatsModifiers.RemoveAll(x => x.modifier == modifier);
    }
    public void RemoveModifier(object source)
    {
        StatsModifiers.RemoveAll(x => x.source == source);
    }
    private void HittedVibration(HealthEntity a, DamageSource b)
    {
        if (OnHitFeedback)
        {
            var go = Instantiate(OnHitFeedback);
            (go.GetComponent<MMF_Player>().FeedbacksList[0] as MMF_CinemachineImpulse).m_ImpulseDefinition.AmplitudeGain = Mathf.Min(b.amount, 10);
        }
    }
}
