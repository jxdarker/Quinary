using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InfinityItemStock : ItemRenderer
{
    public ItemDefinition definition;
    public InfinityVendingMachine ui;
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (!DragSlot.Dragging)
        {
            DragSlot.Dragging = DragSlot.GetNewDragSlot();
            var dragSlot = DragSlot.Dragging.GetComponent<DragSlot>();
            ref var dragItem = ref dragSlot.Item;
            dragItem = new ItemStack(definition, definition.MaxStackSize);
            GameManager.Instance.OpeningGui.BroadcastMessage("OnClickItemStock", this);
            dragSlot.UpdateDisplay(dragItem);
        }
    }
}