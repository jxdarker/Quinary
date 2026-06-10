using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserGun : ModularItem, IDischargable, IQuickSlotUsable, ILaserItem, IModular
{
    public GameObject LaserFeedback;
    public Shader Shader;
    public Texture2D Base;
    public void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand && stack.CanUpdatePower(-1))
        {
            DischargeStart(stack, player);
        }
    }
    public void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand)
        {
            DischargeEnd(stack, player);
        }
    }

    /*
     * Modular
     */
    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(Sight),
            1 => typeof(LaserEmitter),
            2 => typeof(Casing),
            3 => typeof(Lens),
            _ => null
        };
    }
    public override int GetMaxDurability(ItemStack stack)
    {
        var c = stack.GetPartMaterialLabel<Casing>();
        return 20 * (c.Hardness + c.Toughness) - 5 * Mathf.Abs(c.Hardness - c.Toughness);
    }
    public void DischargeStart(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StartDischarge(stack, player, LaserFeedback);
        DischargeHandler.Get(player).Feedback.GetComponent<LaserFeedback>().Initialize(stack, player);
    }
    public void DischargeEnd(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StopDischarge(stack, player);
    }
    public virtual void OnDamageTick(ItemStack stack, GameObject player, GameObject victim)
    {
        var effectable = player.GetComponent<EffectableEntity>();
        victim.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Radiation, Mathf.Min(10, GetDamage(stack, player)) + (effectable.HasEffect("Overclock") ? 1 : 0)), player);
    }
    public int GetDamage(ItemStack stack, GameObject player = null)
    {
        var ps = stack.GetPartDefinition<LaserEmitter>();
        if (ps.name == "EntropogoniaLaserEmitter") return stack.GetPartDefinition<LaserEmitter>().Damage + Mathf.FloorToInt((player?.GetComponent<PlayerInventory>().MainUsingTime * 1.5f ?? 0f));
        else return stack.GetPartDefinition<LaserEmitter>().Damage;
    }
    public float GetDamageTime(ItemStack stack)
    {
        return 1 / (stack.GetPartDefinition<LaserEmitter>().DamageSpeed + (stack.GetPartDefinition<Lens>()?.SpeedModifier ?? 0));
    }
    public float GetLaserWidth(ItemStack stack)
    {
        return 0.3f + (stack.GetPartDefinition<Lens>()?.WidthModifier ?? 0);
    }
    public float GetPowerConsumeSpeed(ItemStack stack)
    {
        return stack.GetPartDefinition<LaserEmitter>().PowerCostSpeed;
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var casingdef = stack.tags.GetPartTag<Casing>();
        return (sta + casingdef.material.Stability, mes + casingdef.material.Mesatude);
    }
    public override bool ShouldDisplayPowerBar(ItemStack stack)
    {
        return true;
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("DamageInterval", GetDamageTime(stack).ToString());
        yield return new ItemStats("LaserWidth", GetLaserWidth(stack).ToString());
        yield return new ItemStats("PowerConsumeSpeed", GetPowerConsumeSpeed(stack).ToString());
        yield return new ItemStats("Damage", GetDamage(stack).ToString());
    }
    public override Material GetRenderMaterial(ItemStack itemStack)
    {
        Material mat = new(Shader);

        mat.SetTexture("_Base", Base);

        var casingT = itemStack.GetPartDefinition<Casing>();
        var casingC = itemStack.GetPartMaterialLabel<Casing>()?.Color ?? Color.white;
        if (casingT?.PartOverlays.TryGetValue(itemStack.definition, out var a) ?? false) mat.SetTexture("_Casing", a);
        mat.SetColor("_CasingColor", casingC);

        var sourceT = itemStack.GetPartDefinition<LaserEmitter>();
        var sourceC = itemStack.GetPartDefinition<LaserEmitter>()?.Color ?? Color.white;
        if (sourceT?.PartOverlays.TryGetValue(itemStack.definition, out var b)?? false) mat.SetTexture("_Source", b);
        mat.SetColor("_SourceColor", sourceC);

        return mat;
    }
    public RepairType GetRepairableType() => RepairType.Cleanse;
}