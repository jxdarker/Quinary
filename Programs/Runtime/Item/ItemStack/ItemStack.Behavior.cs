using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public partial class ItemStack
{
    public event Action<ItemStack, GameObject, Collider2D> OnItemHit;
    public void TriggerOnItemHit(ItemStack stack, GameObject hitter, Collider2D hitted)
    {
        OnItemHit?.Invoke(stack, hitter, hitted);
    }
}