using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.Utilities;
using System;
using UnityEngine.Events;
using Sirenix.Serialization;
using System.Linq;

public class ItemStorage
{
    [HorizontalGroup(Width = 400)]
    public ItemStack[,] Items;

    public ItemContainerFilterType Whitelist;
    public ItemContainerFilterType Blacklist;

    public event Action OnStorageChange;
    public bool DropIfCloseGui;
    public ItemStorage(Vector2Int size, ItemContainerFilterType whitelist, ItemContainerFilterType blacklist)
    {
        Items = new ItemStack[size.x, size.y];
        this.Whitelist = whitelist;
        this.Blacklist = blacklist;
    }
    public ItemStorage(ItemStack[,] list)
    {
        Items = list;
    }
    public ItemStorage()
    {

    }
    public virtual void SetItem(ItemStack itemToSet, (int x, int y) pos, bool callEvent = true)
    {
        Items[pos.x, pos.y] = itemToSet;
        if (callEvent) OnStorageChange?.Invoke();
    }
    public virtual void CostItem(ItemStack itemToSet, (int x, int y) pos, bool callEvent = true)
    {
        Items[pos.x, pos.y] = itemToSet;
        if (callEvent) OnStorageChange?.Invoke();
    }
    /*
     * 回傳是否成功
     */
    public virtual bool AddItem(ItemStack itemToAdd)
    {
        //若有一樣之物可疊加，就疊加
        for (int j = 0; j < Items.GetLength(1); j++)
        {
            for (int i = 0; i < Items.GetLength(0); i++)
            {
                if (Items[i, j] != null && TryStack(ref itemToAdd, ref Items[i, j], false))
                {
                    OnStorageChange?.Invoke();
                    return true;
                }
            }
        }
        //若無，找空位
        for (int j = 0; j < Items.GetLength(1); j++)
        {
            for (int i = 0; i < Items.GetLength(0); i++)
            {
                if (Items[i, j] == null)
                {
                    SetItem(itemToAdd, (i, j), false);
                    OnStorageChange?.Invoke();
                    return true;
                }
            }
        }
        return false;
    }
    public virtual bool ConsumeItem((int i, int j) index, int cost)
    {
        if (Items[index.i, index.j] != null && Items[index.i, index.j].amount >= cost)
        {
            Items[index.i, index.j].amount -= cost;
            if (Items[index.i, index.j].amount == 0) RemoveItem(ref Items[index.i, index.j]);
            OnStorageChange.Invoke();
            return true;
        }
        return false;
    }
    public virtual bool ConsumeItem(ItemDefinition item, int cost)
    {
        for (int j = 0; j < Items.GetLength(1); j++)
        {
            for (int i = 0; i < Items.GetLength(0); i++)
            {
                if (Items[i, j] != null && Items[i, j].definition.name == item.name && Items[i, j].amount >= cost) //因為Addressables裡的Reference和直接給的Reference有可能不一樣
                {
                    Items[i, j].amount -= cost;
                    if (Items[i, j].amount == 0) RemoveItem(ref Items[i, j]);
                    OnStorageChange.Invoke();
                    return true;
                }
            }
        }
        return false;
    }
    public void RemoveItem(ref ItemStack stack)
    {
        if (stack != null)
        {
            stack = null;
            OnStorageChange();
        }
    }
    public bool TryStack(ref ItemStack fromItem, ref ItemStack toItem, bool callEvent = true)
    {
        return StackTo(this, ref fromItem, this, ref toItem, callEvent);
    }
    public static void TrySwapItem(ItemStorage storage1, ref ItemStack item1, ItemStorage storage2, ref ItemStack item2)
    {
        var temp = item1;
        item1 = item2;
        item2 = temp;
        TwoStorageChange(storage1, storage2);
    }
    /*
     * 回傳是否剩 0，若物品無法疊加直接回傳0
     */
    public static bool StackTo(ItemStorage from, ref ItemStack fromItem, ItemStorage to, ref ItemStack toItem, bool callEvent = true)
    {
        if (fromItem.CanStackTo(toItem))
        {
            var left = fromItem.StackTo(toItem);
            if (!left) from.RemoveItem(ref fromItem);

            if (callEvent) TwoStorageChange(from, to);
            return left;
        }
        else return false;
    }
    public static void StorageChange(ItemStorage storage)
    {
        storage.OnStorageChange?.Invoke();
    }
    public static void TwoStorageChange(ItemStorage storage1, ItemStorage storage2)
    {
        storage1.OnStorageChange?.Invoke();
        if (storage1 != storage2) storage2.OnStorageChange?.Invoke();
    }
    public bool IsAllowedItemStack(ItemStack item)
    {
        if (item == null) return true;
        else if (Whitelist != 0) return (Whitelist & item.definition.FilterType) != 0; //Any一樣即可
        else if (Blacklist != 0) return (Blacklist & item.definition.FilterType) == 0; //All不一樣即可
        else return true;
    }
    public static void DropItemStack(Vector3 position, Vector2 direction, ItemStorage storage, ref ItemStack item)
    {
        var ie = ItemFacility.CreateGameObjectWithForce(item, position, direction);
        item = null;
        storage.OnStorageChange.Invoke();
    }
    public ItemStack this[int x, int y]
    {
        get
        {
            return Items[x, y];
        }
        set
        {
            Items[x, y] = value;
        }
    }
    public ItemStack this[Vector2Int xy]
    {
        get
        {
            return Items[xy.x ,xy.y];
        }
        set
        {
            Items[xy.x, xy.y] = value;
        }
    }
    public static ItemStorage operator +(ItemStorage a, ItemStack b)
    {
        a.AddItem(b);
        return a;
    }
}
