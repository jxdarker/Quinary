using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class Crossbow : AbstractShootable, IModular, IQuickSlotUsable, INeedAmmo
{
    public List<Ammo> Ammos;
    public GameObject CockFeedback;
    public GameObject ShootFeedback;
    public Shader Shader;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var ammo = stack.tags.GetAmmoTag();
        if (hand == Hand.MainHand)
        {
            if (CanShoot(stack, player))
            {
                Shoot(stack, player);
            }
            else if(!ammo.Setup)
            {
                Instantiate(CockFeedback, player.transform.position, Quaternion.identity);
                player.GetComponent<ActionEntity>().TryStartProgressAction(CockingTime(stack), () => Cock(stack, player), true, true, CockingMaxMoveStatus(stack));
            }
        }
    }

    public Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(Sight),
            1 => typeof(Bowlimb),
            2 => typeof(Bowstring),
            3 => typeof(Cocker),
            _ => null
        };
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("MaxEnergy", MaxEnergy(stack).ToString());
        yield return new ItemStats("Weight", Weight(stack).ToString());
        yield return new ItemStats("RecoilForce", RecoilForce(stack).ToString());
    }

    public override Sprite GetIcon(ItemStack itemStack)
    {
        return base.GetIcon(itemStack);
    }
    public void Cock(ItemStack stack, GameObject shooter)
    {
        stack.tags.GetAmmoTag().Setup = true;
    }
    public override void Shoot(ItemStack stack, GameObject shooter)
    {
        CreateProjectile(stack, shooter, shooter.transform.Find("ShootHandler").GetComponent<ShootHandler>());

        //後座力
        var magnitude = Random.Range(-40, -30);
        shooter.GetComponent<Rigidbody2D>().AddForce(magnitude * Vector2Extension.DegToVec(shooter.transform.rotation.eulerAngles.z));

        stack.tags.GetAmmoTag().Ammo = null;
        stack.tags.GetAmmoTag().Setup = false;
    }
    protected override IEnumerable<GameObject> CreateProjectile(ItemStack stack, GameObject shooter, ShootHandler handler)
    {
        var ammo = stack.tags.GetAmmoTag().Ammo;
        return ammo.InstantialProjectiles(stack, shooter, handler, GetProjectileSpeed(stack));
    }

    /*
     * Crossbow
     */
    public virtual int MaxEnergy(ItemStack stack)
    {
        return stack.GetPartDefinition<Bowlimb>().MaxEnergy
            + stack.GetPartMaterialLabel<Bowlimb>().Toughness;
    }
    public virtual int Weight(ItemStack stack)
    {
        return stack.GetPartDefinition<Bowlimb>().Weight
            + stack.GetPartMaterialLabel<Bowlimb>().Density;
    }
    public virtual int RecoilForce(ItemStack stack)
    {
        return stack.GetPartDefinition<Bowlimb>().MaxEnergy
            - stack.GetPartMaterialLabel<Bowlimb>().Density;
    }
    public virtual float CockingTime(ItemStack stack)
    {
        Debug.Log(15f / (10f - (stack.GetPartDefinition<Bowlimb>().MaxEnergy + stack.GetPartDefinition<Cocker>()?.CockingSpeedModify ?? 0f)));
        return  15f / (10f - (stack.GetPartDefinition<Bowlimb>().MaxEnergy + stack.GetPartDefinition<Cocker>()?.CockingSpeedModify ?? 0f));
    }
    public virtual MoveStatusEnum CockingMaxMoveStatus(ItemStack stack)
    {
        return stack.GetPartDefinition<Cocker>()?.MaxMoveStatus ?? MoveStatusEnum.Walk;
    }
    public virtual bool TwoHandedOnCocking(ItemStack stack)
    {
        return stack.GetPartDefinition<Cocker>()?.TwoHanded ?? false;
    }
    public virtual float ProjectileStability(ItemStack stack)
    {
        return stack.GetPartDefinition<Bowlimb>().AimStability
            + stack.GetPartDefinition<Bowstring>().Damping
            + stack.GetPartMaterialLabel<Bowstring>().Toughness
            - stack.GetPartMaterialLabel<Bowstring>().Hardness;
    }
    /*
     * Projectile
     */
    public bool IsValidAmmo(ItemStack stack)
    {
        return Ammos.Contains(stack.definition);
    }

    public override float GetProjectileSpeed(ItemStack stack)
    {
        return (stack.GetPartDefinition<Bowlimb>().MaxEnergy
            + stack.GetPartDefinition<Bowstring>().ProjectileSpeedModify
            + stack.GetPartMaterialLabel<Bowstring>().Toughness) * 2 + stack.tags.GetAmmoTag().Ammo.BaseSpeed;
    }

    public override float GetTimeBetweenShoot(ItemStack stack, GameObject player)
    {
        return 0;
    }

    public override float GetDelayBeforeShoot(ItemStack stack)
    {
        return 0;
    }

    public override GameObject GetProjectile(ItemStack stack)
    {
        var ammo = stack.tags.GetAmmoTag().Ammo as Ammo;
        return ammo.Projectile;
    }

    protected override void PlayShootFeedback(ItemStack stack, GameObject actor)
    {
        Instantiate(ShootFeedback, actor.transform.position, Quaternion.identity);
    }
    public override bool CanShoot(ItemStack stack, GameObject player)
    {
        var ammo = stack.tags.GetAmmoTag();
        return ammo.Setup && ammo.Ammo != null;
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var limbdef = stack.tags.GetPartTag<Bowlimb>();
        var stringdef = stack.tags.GetPartTag<Bowstring>();
        return (sta + Mathf.CeilToInt((limbdef.material.Stability + stringdef.material.Stability) / 2f), mes + Mathf.CeilToInt((limbdef.material.Mesatude + stringdef.material.Mesatude) / 2f));
    }
    public override Material GetRenderMaterial(ItemStack itemStack)
    {
        Material mat = new(Shader);

        var bowlimbT = itemStack.GetPartDefinition<Bowlimb>();

        mat.SetTexture("_Base", bowlimbT.BaseOverlays[itemStack.definition]);

        var bowlimbC = itemStack.GetPartMaterialLabel<Bowlimb>()?.Color ?? Color.white;
        mat.SetTexture("_Bowlimb", bowlimbT.PartOverlays[itemStack.definition]);
        mat.SetColor("_BowlimbColor", bowlimbC);

        var bowstringC = itemStack.GetPartMaterialLabel<Bowstring>()?.Color ?? Color.white;
        mat.SetTexture("_Bowstring", bowlimbT.BowstringOverlays[itemStack.definition]);
        mat.SetColor("_BowstringColor", bowstringC);
        return mat;
    }
    public RepairType GetRepairableType() => RepairType.Cleanse;
}