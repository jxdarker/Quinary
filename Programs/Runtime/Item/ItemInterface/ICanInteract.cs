using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICanInteract
{
    public bool CanInteractWith(ItemStack item, ItemStack target, GameObject user);
    public void InteractWith(ItemStack item, ItemStack target, GameObject user);
}
