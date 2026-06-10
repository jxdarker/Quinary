using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDischargable
{
    public void DischargeStart(ItemStack stack, GameObject player);
    public void DischargeEnd(ItemStack stack, GameObject player);
}