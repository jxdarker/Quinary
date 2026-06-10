using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public partial class ItemStack
{

    public ItemDefinition definition;
    public int amount;

    public ItemStack(ItemDefinition definition, int amount = 1)
    {
        this.definition = definition;
        this.amount = amount;
        this.tags = new();
    }
    public ItemStack()
    {
        amount = 1;
        tags = new();
    }
    public ItemStack(ItemStack stack)
    {
        this.definition = stack.definition;
        this.amount = stack.amount;
        this.tags = stack.tags;
    }
    /*
     * 嘗試將此物品疊於 stack ，回傳此物是否有剩
     */
    public bool StackTo(ItemStack stack)
    {
        var total = stack.amount + amount;
        if (total > definition.MaxStackSize)
        {
            stack.amount = definition.MaxStackSize;
            amount = definition.MaxStackSize - total;
            return true;
        }
        else
        {
            stack.amount = total;
            amount = 0;
            return false;
        }
    }
    public bool CanStackTo(ItemStack stack) => stack?.definition.name == definition.name; //因為Addressables裡的Reference和直接給的Reference有可能不一樣
    public Sprite GetIcon()
    {
        return definition?.GetIcon(this);
    }
    public Material GetMaterial()
    {
        return definition?.GetRenderMaterial(this);
    }
    public static void Cost(ref ItemStack stack, int cost)
    {
        if (stack.amount > cost) stack.amount -= cost;
        else stack = null;
        PlayerHUD.Instance.UpdateHand();
    }
}