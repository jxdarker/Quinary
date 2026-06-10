using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IQuickSlotUsable
{
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void UseTick(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void HoldStart(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void HoldTick(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void HoldEnd(Hand hand, ItemStack stack, GameObject player)
    {

    }
}
