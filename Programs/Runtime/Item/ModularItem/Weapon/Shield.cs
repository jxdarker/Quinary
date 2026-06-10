using MoreMountains.Tools;
using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : ItemDefinition, IModular, IBlockable, IQuickSlotUsable, IDashable
{
    public Shader Shader;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var blocking = player.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Block");

        if (hand == Hand.MainHand && blocking)
        {
            player.GetComponent<ActionEntity>().TryStartAction(Dash(stack, player), MoveStatusEnum.Walk);
        }
        else if(hand == Hand.OffHand)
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
    //雖然是Dash 但其實是Bash
    public virtual IEnumerator Dash(ItemStack stack, GameObject actor)
    {
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Block"));

        var time = 0f;
        while (time < 0.2f)
        {
            actor.GetComponent<Rigidbody2D>().AddForce(100 * actor.ObjToDir());
            time += Time.fixedDeltaTime;
            yield return null;
        }

        actor.GetComponent<Animator>().SetTrigger("Bash");

        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Bash"));
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Block"));
    }
    public void BlockStart(ItemStack stack, GameObject actor)
    {
        BlockHandler.Get(actor).gameObject.SetActive(true);
        BlockHandler.Get(actor).StartBlock(stack, actor);
    }
    public void BlockEnd(ItemStack stack, GameObject actor)
    {
        BlockHandler.Get(actor).gameObject.SetActive(false);
        BlockHandler.Get(actor).EndBlock(stack, actor);
    }

    public bool CanBlockDamage(DamageSource source)
    {
        return source.type is DamageType.Sharp or DamageType.Blunt or DamageType.Projectile;
    }

    public float GetMaxBlockDamage(ItemStack stack)
    {
        return  3f + stack.GetPartDefinition<ShieldPlate>().Block * 0.75f + stack.GetPartMaterialLabel<ShieldPlate>().Toughness * 0.2f;
    }

    public Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(ShieldPlate),
            1 => typeof(Grip),
            _ => null
        };
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var casingdef = stack.tags.GetPartTag<ShieldPlate>();
        return (sta + casingdef.material.Stability, mes + casingdef.material.Mesatude);
    }
    public override Material GetRenderMaterial(ItemStack itemStack)
    {
        Material mat = new(Shader);

        var plateT = itemStack.GetPartDefinition<ShieldPlate>();
        var plateC = itemStack.GetPartMaterialLabel<ShieldPlate>()?.Color ?? Color.white;
        mat.SetTexture("_Base", plateT.Base);
        if (plateT?.PartOverlays.TryGetValue(itemStack.definition, out var a) ?? false) mat.SetTexture("_ShieldPlate", a);
        mat.SetColor("_ShieldPlateColor", plateC);

        return mat;
    }
    public virtual RepairType GetRepairableType() => RepairType.Putty;
}
