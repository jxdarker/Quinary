using Parts;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlasmaGun : AbstractGun, IModular
{
    public GameObject Projectile;
    public GameObject ShootFeedback;

    public Shader Shader;
    public Texture2D Base;
    /*
     * Modular
     */
    public Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(Sight),
            1 => typeof(MagnetRail),
            2 => typeof(Casing),
            3 => typeof(PlasmaSource),
            _ => null
        };
    }
    public override int GetMaxDurability(ItemStack stack)
    {
        var c = stack.GetPartMaterialLabel<Casing>();
        return 20 * (c.Hardness + c.Toughness) - 5 * Mathf.Abs(c.Hardness - c.Toughness);
    }
    /*
     * Ranged
     */
    public override bool CanShoot(ItemStack stack, GameObject player)
    {
        return stack.CanUpdatePower(-PowerCostPerShoot(stack));
    }
    public int PowerCostPerShoot(ItemStack stack)
    {
        return stack.GetPartDefinition<PlasmaSource>().PowerCost;
    }
    public override float GetProjectileSpeed(ItemStack stack)
    {
        return stack.GetPartDefinition<MagnetRail>()?.ProjectileSpeed ?? 20f;
    }
    public override float GetTimeBetweenShoot(ItemStack stack, GameObject player = null)
    {
        var ps = stack.GetPartDefinition<PlasmaSource>();
        if (ps.name == "EntropogoniaPlasmaSource") return 1f / (ps.ShootSpeed + player?.GetComponent<PlayerInventory>().MainUsingTime * 2 ) ?? 1f;
        else return 1f / (ps.ShootSpeed);
    }
    public override float GetDelayBeforeShoot(ItemStack stack)
    {
        return stack.GetPartDefinition<PlasmaSource>().ChargeTime + stack.GetDurabilityPercentage() * 1.5f;
    }
    public override int Magnificant(ItemStack stack)
    {
        return stack.GetPartDefinition<Sight>()?.Magnificant ?? 0;
    }
    public override Sprite GetReticle(ItemStack stack)
    {
        return stack.GetPartDefinition<Sight>()?.Reticle;
    }
    public override GameObject GetDot(ItemStack stack)
    {
        return stack.tags.GetPartTag<Sight>()?.modifications?.GetModifaction<UnderbarrelDotLaser>()?.DotFeedback;
    }
    public override bool ShouldDisplayPowerBar(ItemStack stack)
    {
        return true;
    }
    protected override void UpdateAmmo(ItemStack stack)
    {
        stack.UpdatePower(-PowerCostPerShoot(stack));
    }
    protected override void PlayShootFeedback(ItemStack stack, GameObject actor)
    {
        Instantiate(ShootFeedback, ShootHandler.Get(actor).transform.position, ShootHandler.Get(actor).transform.rotation);
    }
    public override GameObject GetProjectile(ItemStack stack)
    {
        return Projectile;
    }
    public override void Shoot(ItemStack stack, GameObject shooter)
    {
        shooter.GetComponent<Animator>().SetTrigger("Shoot");
        var effectable = shooter.GetComponent<EffectableEntity>();
        var overclockbonus = effectable.HasEffect("Overclock") ? 0.5f : 0;
        GameManager.Instance.SetItemStackCooldown(stack, Mathf.Max(GetTimeBetweenShoot(stack, shooter) - overclockbonus, 0.1f));
        CreateProjectile(stack, shooter, ShootHandler.Get(shooter));
        PlayShootFeedback(stack, shooter);
        ApplyRecoilForce(stack, shooter);
        UpdateAmmo(stack);
    }

    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var casingdef = stack.tags.GetPartTag<Casing>();
        return (sta + casingdef.material.Stability + 1, mes + casingdef.material.Mesatude);
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("ProjectileSpeed", GetProjectileSpeed(stack).ToString());
        yield return new ItemStats("TimeBetweenShoot", GetTimeBetweenShoot(stack).ToString());
        yield return new ItemStats("EnergyCost", PowerCostPerShoot(stack).ToString());
    }
    public override Material GetRenderMaterial(ItemStack itemStack)
    {
        Material mat = new(Shader);

        mat.SetTexture("_Base", Base);

        var casingT = itemStack.GetPartDefinition<Casing>();
        var casingC = itemStack.GetPartMaterialLabel<Casing>()?.Color ?? Color.white;
        if (casingT?.PartOverlays.TryGetValue(itemStack.definition, out var a) ?? false) mat.SetTexture("_Casing", a);
        mat.SetColor("_CasingColor", casingC);

        var sourceT = itemStack.GetPartDefinition<PlasmaSource>();
        var sourceC = itemStack.GetPartDefinition<PlasmaSource>()?.Color ?? Color.white;
        if (sourceT?.PartOverlays.TryGetValue(itemStack.definition, out var b) ?? false) mat.SetTexture("_Source", b);
        mat.SetColor("_SourceColor", sourceC);

        return mat;
    }

    public RepairType GetRepairableType() => RepairType.Cleanse;

}
