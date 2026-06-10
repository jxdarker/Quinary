using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBlockable : IDischargable
{
    void IDischargable.DischargeStart(ItemStack stack, GameObject player) => BlockStart(stack, player);
    void IDischargable.DischargeEnd(ItemStack stack, GameObject player) => BlockEnd(stack, player);
    public void BlockStart(ItemStack stack, GameObject actor);
    public void BlockEnd(ItemStack stack, GameObject actor);
    public bool CanBlockDamage(DamageSource source);
    public float GetMaxBlockDamage(ItemStack stack);
}