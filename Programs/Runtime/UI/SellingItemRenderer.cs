using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SellingItemRenderer : ItemRenderer
{
    public VendingMachineUI ui;
    public override void OnPointerClick(PointerEventData eventData)
    {
        var item = ui.VendingMachine.Trades[transform.parent.GetSiblingIndex()].SellItem;
        if (item != null) GameManager.Instance.OpeningGui.BroadcastMessage("OnItemSlotClicked", item);
    }
}
