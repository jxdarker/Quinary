using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dischargable : ItemDefinition, IQuickSlotUsable, IDischargable
{
    public GameObject DischargeFeedback;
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
    public virtual void DischargeStart(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StartDischarge(stack, player, DischargeFeedback);
    }
    public virtual void DischargeEnd(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StopDischarge(stack, player);
    }
}
