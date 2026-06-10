using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : ItemRenderer, IPointerClickHandler
{
    public EquipmentType EquipmentType;
    public override void OnPointerClick(PointerEventData eventData)
    {
        var storage = GameManager.Instance.Player.GetComponent<PlayerInventory>().EquipmentStorage;
        var item = storage.Items[0, (int) EquipmentType];

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            GameManager.Instance.OpeningGui.BroadcastMessage("OnItemSlotClicked", item);
        }
    }
}
