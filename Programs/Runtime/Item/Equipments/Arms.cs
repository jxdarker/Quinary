using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Parts;
using System.Linq;
using Random = UnityEngine.Random;

public class Arms : Equipment, IQuickSlotUsable, IHasFluid
{
    public GameObject PunchFeedback;
    public virtual void UseTick(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand && player.GetComponent<PlayerStatus>().UpdatePowerIfEnough(5))
        {
            player.GetComponent<ActionEntity>().TryStartAction(Punch(stack, player), MoveStatusEnum.None);
        }
    } 
    /*
     * ®±À»
     */
    public IEnumerator Punch(ItemStack stack, GameObject actor)
    {
        var speed = CalculatePunchSpeed(stack, actor) * (actor.GetComponent<EffectableEntity>().HasEffect("Focused") ? 1.4f : 1f);
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
        actor.GetComponent<Animator>().speed = speed;
        actor.GetComponent<Animator>().SetTrigger("Punch");
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Punch"));

        MeleeHandler.Get(actor).Punch(PunchFeedback, speed, actor, stack, OnHit);

        var magnitude = Random.Range(400, 300);
        actor.GetComponent<Rigidbody2D>().AddForce(magnitude * FacingUtilities.ObjToDir(actor));
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
        actor.GetComponent<Animator>().speed = 1;
    }
    public void OnHit(ItemStack stack, GameObject hitter, Collider2D hitted)
    {
        if (hitted.GetComponent<HealthEntity>() != null)
        {
            hitted.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Blunt, CalculatePunchDamage(stack, hitter)));
        }
        if (hitted.GetComponent<Rigidbody2D>() != null)
        {
            hitted.GetComponent<Rigidbody2D>().AddForce(FacingUtilities.ObjToDir(hitter) * CalculatePunchForce(stack, hitter));
        }
    }
    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(HandMorph),
            1 => typeof(Skeleton),
            2 => typeof(ArtificialMuscle),
            _ => null
        };
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var sk = stack.tags.GetPartTag<Skeleton>();
        return (sta + sk.material.Stability, mes + sk.material.Mesatude);
    }
    private float CalculatePunchSpeed(ItemStack stack, GameObject actor)
    {
        var str = actor.GetComponent<PlayerStatus>().Strength * 0.1f;
        var density = (stack.GetPartMaterialLabel<Skeleton>().Density - 5) * 0.1f;
        return 1f + str - density;
    }
    private int CalculatePunchDamage(ItemStack stack, GameObject actor)
    {
        return Mathf.CeilToInt((stack.GetPartMaterialLabel<Skeleton>().Density + stack.GetPartMaterialLabel<Skeleton>().Hardness) / 3f);
    }
    public float GetPunchSpeed(ItemStack stack)
    {
        var density = (stack.GetPartMaterialLabel<Skeleton>().Density - 5) * 0.1f;
        return 1f - density;
    }
    public int GetPunchDamage(ItemStack stack)
    {
        return Mathf.CeilToInt((stack.GetPartMaterialLabel<Skeleton>().Density + stack.GetPartMaterialLabel<Skeleton>().Hardness) / 3f);
    }
    public HandMorph GetMorph(ItemStack stack)
    {
        return stack.GetPartDefinition<HandMorph>();
    }
    private float CalculatePunchForce(ItemStack stack, GameObject actor)
    {
        return (stack.GetPartMaterialLabel<Skeleton>().Density + stack.GetPartMaterialLabel<Skeleton>().Hardness) * 5f;
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("PunchSpeed", GetPunchSpeed(stack));
        yield return new ItemStats("PunchDamage", GetPunchDamage(stack));
        yield return new ItemStats("Strength", stack.GetPartDefinition<ArtificialMuscle>().Strength);
        yield return new ItemStats("Dexterity", stack.GetPartDefinition<ArtificialMuscle>().Dexterity);
        var morph = GetMorph(stack);
        if (morph) yield return new ItemStats("Morph", GetMorph(stack), true, "PartName");
        else yield return new ItemStats("Morph", "None", true);
    }
    public override bool ShouldDisplayFuelBar(ItemStack stack)
    {
        return true;
    }
    public FluidDefinition GetCurrentFluid(ItemStack stack)
    {
        var a = stack.tags.GetOrCreateFluidTag().Amount;
        var fd = stack.tags.GetOrCreateFluidTag().Fluid;
        return a != 0 ? fd : null;
    }

    public int GetCurrentFluidAmount(ItemStack stack)
    {
        return stack.tags.GetOrCreateFluidTag().Amount;
    }

    public int GetFluidCapacity(ItemStack stack) => 20;

    public override RepairType GetRepairableType() => RepairType.Lubricate;
}
