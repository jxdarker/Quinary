using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DischargableMorph : HandMorph, IDischargable
{
    public GameObject Feedback;

    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        DischargeStart(stack, player);
    }

    public override void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {
        DischargeEnd(stack, player);
    }

    public virtual void DischargeStart(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StartDischarge(stack, player, Feedback);
    }
    public virtual void DischargeEnd(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StopDischarge(stack, player);
    }
}
