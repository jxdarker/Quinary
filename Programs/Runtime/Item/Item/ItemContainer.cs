using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemContainer : ItemDefinition, IItemStorage, ICanInteract
{
    public ItemContainerFilterType Whitelist;
    public ItemContainerFilterType Blacklist;
 
    public int Size;
    public int QuickSlotSize;
    public float MovementSpeedModifier;
    public float FuelConsumeSpeedModifier;
    public bool CanInteractWith(ItemStack item, ItemStack target, GameObject user)
    {
        return false;
    }

    public override ItemStorage GetItemStorage(ItemStack stack)
    {
        if (stack.tags.GetTag<StorageTag>() == null)
        {
            stack.tags.Add(new StorageTag(Size, Whitelist, Blacklist));
        }
        return stack.tags.GetTag<StorageTag>().Storage;
    }
    public void InteractWith(ItemStack item, ItemStack target, GameObject user)
    {

    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("ItemCapacity", Size * 5);
        if (Whitelist != 0)
        {
            yield return new ItemStats("Whitelist", Whitelist);
        }
        if (Blacklist != 0)
        {
            yield return new ItemStats("Blacklist", Blacklist);
        }
        yield return new ItemStats("MovementSpeedModifier", MovementSpeedModifier);
        yield return new ItemStats("FuelConsumeSpeedModifier", FuelConsumeSpeedModifier);
    }
}
