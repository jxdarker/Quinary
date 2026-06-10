using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Random = UnityEngine.Random;

public class HealthEntity : SerializedMonoBehaviour
{
    public event Action OnHealthUpdate;
    public event Action<HealthEntity, DamageSource> OnAttacked;
    public event Action<DamageSource> OnDamage;
    public event Action<int> OnHeal;
    public event Action<DamageSource> OnBlocked;
    public event Action OnDead;
    public int Health;
    public int MaximumHealth;
    public DamageDebuffEntityType DebuffType;
    public virtual DamageResult Damage(DamageSource source, GameObject inflictor = null)
    {
        var handler = BlockHandler.Get(gameObject);
        if (IsDodged(ref source, inflictor))
        {
            ShowDodgedPopup();
            return DamageResult.Dodged;
        }
        else if (handler != null && handler.IsBlocking() && handler.CanBlockDamage(source) && inflictor != null && InBlockingAngle())
        {
            OnBlocked?.Invoke(source);
            handler.PoseDamageOnBlockAccumulator(source);
            ShowBlockedPopup();
            return DamageResult.Blocked;
        }
        else
        {
            OnAttacked?.Invoke(this, source);

            TransformDamage(ref source, inflictor);
            DefenseDamage(ref source, inflictor);
            if (source.amount != 0)
            {
                UpdateHealth(-source.amount);
                ApplyDamageDebuff(source);
                OnDamage?.Invoke(source);
            }

            ShowDamagePopup(source);
            gameObject.TriggerSoundEvent("Damaged");
            return DamageResult.Hit;
        }

        bool InBlockingAngle()
        {
            var z1 = transform.rotation;
            var z2 = ((Vector2)(inflictor.transform.position - transform.position)).DirToQuat();
            return Quaternion.Angle(z1, z2) < 90;
        }
    }
    public virtual void Heal(int amount, GameObject inflictor = null)
    {
        var dif = UpdateHealth(amount);
        OnHeal?.Invoke(dif);
        ShowHealPopup(dif);
    }

    public int UpdateHealth(int value)
    {
        int oldHealth = Health;
        Health += value;
        if (Health < 0) Health = 0;
        if (Health > MaximumHealth) Health = MaximumHealth;

        int actualChange = Health - oldHealth;

        OnHealthUpdate?.Invoke();
        if (Health == 0)
        {
            OnDead?.Invoke();
        }

        return actualChange;
    }

    public virtual void ApplyDamageDebuff(DamageSource source)
    {
        var entity = GetComponent<EffectableEntity>();
        if (entity == null) return;

        EffectInstance? ein = (DebuffType, source.type, source.amount) switch
        {
            (DamageDebuffEntityType.Human, DamageType.Sharp, > 3) => new EffectInstance(Effect.GetEffect("Bleeding"), (source.amount - 3) * 2f),
            (_, DamageType.Blunt or DamageType.Explosion, > 4) => new EffectInstance(Effect.GetEffect("Dizzy"), source.amount - 4),
            (DamageDebuffEntityType.Gynoid, DamageType.Sharp, > 3) => new EffectInstance(Effect.GetEffect("ShortCircuit"), (source.amount - 3) * 2f),
            _ => null
        };

        if (ein is EffectInstance ei) entity.ProlongEffect(ei);
    }
    protected virtual void TransformDamage(ref DamageSource source, GameObject inflictor = null)
    {

    }
    protected virtual void DefenseDamage(ref DamageSource source, GameObject inflictor = null)
    {

    }
    protected virtual bool IsDodged(ref DamageSource source, GameObject inflictor = null)
    {
        return false;
    }
    private void ShowDamagePopup(DamageSource source)
    {
        var popup = Addressables.LoadAssetAsync<GameObject>("DamagePopup").WaitForCompletion();
        var go = Instantiate(popup);

        go.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        go.GetComponent<TextMesh>().text = source.amount.ToString();
        go.GetComponent<TextMesh>().color = source.type.GetColor();
    }
    private void ShowDodgedPopup()
    {
        var popup = Addressables.LoadAssetAsync<GameObject>("DamagePopup").WaitForCompletion();
        var go = Instantiate(popup);

        go.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        go.GetComponent<TextMesh>().text = "Dodged";
        go.GetComponent<TextMesh>().color = new Color(0.75f, 0.75f, 0.75f);
    }
    private void ShowMissPopup()
    {
        var popup = Addressables.LoadAssetAsync<GameObject>("DamagePopup").WaitForCompletion();
        var go = Instantiate(popup);

        go.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        go.GetComponent<TextMesh>().text = "Miss";
        go.GetComponent<TextMesh>().color = new Color(0.75f, 0.75f, 0.75f);
    }
    private void ShowBlockedPopup()
    {
        var popup = Addressables.LoadAssetAsync<GameObject>("DamagePopup").WaitForCompletion();
        var go = Instantiate(popup);

        go.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        go.GetComponent<TextMesh>().text = "Blocked";
        go.GetComponent<TextMesh>().color = new Color(0.75f, 0.75f, 0.75f);
    }
    private void ShowHealPopup(int amount)
    {
        var popup = Addressables.LoadAssetAsync<GameObject>("DamagePopup").WaitForCompletion();
        var go = Instantiate(popup);

        go.transform.position = gameObject.transform.position + new Vector3(0, 1, 0);
        go.GetComponent<TextMesh>().text = amount.ToString();
        go.GetComponent<TextMesh>().color = Color.green;
    }
}
