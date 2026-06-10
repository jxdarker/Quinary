using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILaserItem
{
    public float GetLaserWidth(ItemStack stack);
    public int GetDamage(ItemStack stack, GameObject player);
    public float GetDamageTime(ItemStack stack);
    public void OnDamageTick(ItemStack stack, GameObject player, GameObject victim);
}
