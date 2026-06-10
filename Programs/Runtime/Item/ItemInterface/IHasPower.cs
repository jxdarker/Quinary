using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasPower
{
    public int GetCurrentPower(ItemStack stack);
    public int GetPowerCapacity(ItemStack stack);
    public void UpdatePower(ItemStack stack, int amount);
}
