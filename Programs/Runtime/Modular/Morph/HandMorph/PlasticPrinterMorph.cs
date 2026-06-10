using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlasticPrinterMorph : HandMorph, IHasMode
{
    public List<ItemDefinition> PlasticItems;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var inv = player.GetComponent<PlayerInventory>();
        if (inv.HoldingItem(hand) is ItemStack s && s.definition is IQuickSlotUsable n) n.UseStart(hand, s, player);
    }
    public override void UseTick(Hand hand, ItemStack stack, GameObject player)
    {
        var inv = player.GetComponent<PlayerInventory>();
        if (inv.HoldingItem(hand) is ItemStack s && s.definition is IQuickSlotUsable n) n.UseTick(hand, s, player);
    }
    public override void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {
        var inv = player.GetComponent<PlayerInventory>();
        if (inv.HoldingItem(hand) is ItemStack s && s.definition is IQuickSlotUsable n) n.UseEnd(hand, s, player);
        else
        {
            inv.SetHoldingItem(new ItemStack(PlasticItems[inv.ModeIndex]), hand);
        }
    }
    public int ModeCount() => PlasticItems.Count;
    public Sprite GetModeIcon(int index)
    {
        return PlasticItems[index].GetDefaultIcon();
    }
}
