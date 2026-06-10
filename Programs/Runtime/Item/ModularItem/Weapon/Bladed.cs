using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using MoreMountains.Feedbacks;
using Parts;

public class Bladed : AbstractSwingable, IOnHitTarget, IModular, IBlockable, IQuickSlotUsable
{
    public GameObject SlashFeedback;
    public Shader Shader;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            BlockStart(stack, player);
        }
    }
    public virtual void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            BlockEnd(stack, player);
        }
    }
    /*
     * Attack
     */
    public override void OnHit(ItemStack stack, GameObject assaulter, Collider2D victim)
    {
        if (victim.GetComponent<HealthEntity>() != null)
        {
            stack.ApplyOnAttackTrait(assaulter, victim.gameObject);
            victim.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Sharp, GetDamage(stack)));
            stack.TriggerOnItemHit(stack, assaulter, victim);
        }
    }
    public override float GetSwingSpeed(ItemStack stack)
    {
        var basespeed = 1f + 0.2f * stack.GetPartDefinition<Blade>().SwingSpeed;
        var density = (stack.GetPartMaterialLabel<Blade>().Density - 5) * 0.1f;
        return basespeed + density;
    }
    public override Sector GetSwingSector(ItemStack stack)
    {
        return stack.GetPartDefinition<Blade>().Sector;
    }
    public int GetDamage(ItemStack stack)
    {
        var factor = Mathf.CeilToInt((stack.GetPartMaterialLabel<Blade>().Hardness + stack.GetPartMaterialLabel<Blade>().Density) / 3f);
        return stack.GetPartDefinition<Blade>().Damage - 2 + factor;
    }
    /*
     * Block
     */
    public void BlockStart(ItemStack stack, GameObject actor)
    {
        actor.GetComponent<Animator>().SetBool("Block", true);
    }
    public void BlockEnd(ItemStack stack, GameObject actor)
    {
        actor.GetComponent<Animator>().SetBool("Block", false);
    }
    public float GetMaxBlockDamage(ItemStack stack)
    {
        return stack.GetPartDefinition<Blade>().Block * 20 + stack.GetPartMaterialLabel<Blade>().Toughness * 10;
    }
    public bool CanBlockDamage(DamageSource source)
    {
        return source.type is DamageType.Sharp or DamageType.Blunt;
    }
    /*
     * Part
     */
    public Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(Blade),
            1 => typeof(Grip),
            _ => null
        };
    }

    public override GameObject SwingFeedback(ItemStack stack, GameObject actor)
    {
        return SlashFeedback;
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var casingdef = stack.tags.GetPartTag<Blade>();
        return (sta + casingdef.material.Stability, mes + casingdef.material.Mesatude);
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("ReachRadius", GetSwingSector(stack).Radius.ToString());
        yield return new ItemStats("ReachAngle", GetSwingSector(stack).Angle.ToString());
        yield return new ItemStats("SwingSpeed", GetSwingSpeed(stack).ToString());
        yield return new ItemStats("Damage", GetDamage(stack).ToString());
    }
    public override Material GetRenderMaterial(ItemStack itemStack)
    {
        Material mat = new(Shader);

        var bladeT = itemStack.GetPartDefinition<Blade>();
        var bladeC = itemStack.GetPartMaterialLabel<Blade>()?.Color ?? Color.white;
        mat.SetTexture("_Base", bladeT.Base);
        if (bladeT?.PartOverlays.TryGetValue(itemStack.definition, out var a) ?? false) mat.SetTexture("_Blade", a);
        mat.SetColor("_BladeColor", bladeC);

        return mat;
    }
    public override float HoldingSpeedModifier(ItemStack stack) => stack.GetPartDefinition<Blade>()?.MovementSpeedModifier ?? 0f;
    public virtual RepairType GetRepairableType() => RepairType.Sharpen;
}
