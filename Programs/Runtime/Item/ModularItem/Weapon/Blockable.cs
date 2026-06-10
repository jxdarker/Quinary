using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blockable : ItemDefinition, IBlockable, IQuickSlotUsable
{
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
        return 3f;
    }

}
