using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HandMorph : Morph
{
    public bool CanHoldItem;
    public virtual void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void UseTick(Hand hand, ItemStack stack, GameObject player)
    {

    }
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {

    }
}
