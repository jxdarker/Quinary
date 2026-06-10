using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemSlot : ItemRenderer
{
    protected Vector3 _originalPosition;
    public ItemStorageUI ui;

    public bool CanInteract = true;
    public override void UpdateDisplay(ItemStack stack)
    {
        if (CanInteract)
        {
            if (stack != null)
            {
                base.UpdateDisplay(stack);
            }
            else
            {
                GetComponent<CanvasGroup>().alpha = 0;
                Image.sprite = Addressables.LoadAssetAsync<Sprite>("Transparent").WaitForCompletion();
            }
        }
        else
        {
            GetComponent<CanvasGroup>().alpha = 1;
            Image.sprite = Addressables.LoadAssetAsync<Sprite>("UI/Inventory/lock").WaitForCompletion();
            Image.material = Addressables.LoadAssetAsync<Material>("ItemDefaultMaterial").WaitForCompletion();
            Amount.gameObject.SetActive(false);
            PowerBar.gameObject.SetActive(false);
            FluidBar.gameObject.SetActive(false);
        }
    }
    public virtual void SetInfinityItem(InfinityItemStock infinityItemSlot, ItemStorage dropStorage, ref ItemStack dropitem, int i, int j)
    {
        if (dropitem == null)
        {
            dropStorage.SetItem(new ItemStack(infinityItemSlot.definition, infinityItemSlot.definition.MaxStackSize), (i, j));
        }
    }
    public override void OnPointerClick(PointerEventData eventData)
    {
        var itemStorage = ui.storage;
        var (i, j) = ui.IndexToPos(transform.GetSiblingIndex());
        ref var item = ref itemStorage.Items[i, j];

        if (DragSlot.Dragging)
        {
            var dragSlot = DragSlot.Dragging.GetComponent<DragSlot>();
            ref var dragItem = ref dragSlot.Item;
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (eventData.hovered.Count == 0)
                {
                    ItemStorage.DropItemStack(GameManager.Instance.Player.transform.position, GameManager.Instance.Player.transform.rotation.QuatToDir(), dragSlot.Storage, ref dragItem);
                }
                else if (item != null && item.definition == dragItem.definition)
                {
                    ItemStorage.StackTo(itemStorage, ref item, dragSlot.Storage, ref dragItem);
                }
                else
                {
                    TrySwapItem(itemStorage, ref item, dragSlot.Storage, ref dragItem);
                }
            }
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                InteractItem(itemStorage, ref item, dragSlot.Storage, ref dragItem);
            }
        }
        else if (item != null)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                DragSlot.Dragging = DragSlot.GetNewDragSlot();
                var dragSlot = DragSlot.Dragging.GetComponent<DragSlot>();
                ref var dragItem = ref dragSlot.Item;
                ItemStorage.TrySwapItem(itemStorage, ref item, dragSlot.Storage, ref dragItem);
                dragSlot.UpdateDisplay(dragItem);
            }
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                GameManager.Instance.OpeningGui.BroadcastMessage("OnItemSlotClicked", item);
            }
        }
        if (DragSlot.Dragging)
        {
            var dragSlot2 = DragSlot.Dragging.GetComponent<DragSlot>();
            ref var dragItem2 = ref dragSlot2.Item;
            if (dragItem2 == null || dragItem2.amount == 0)
            {
                Destroy(DragSlot.Dragging);
                DragSlot.Dragging = null;
            }
        }
    }
    public virtual void TrySwapItem(ItemStorage dragStorage, ref ItemStack dragitem, ItemStorage dropStorage, ref ItemStack dropitem)
    {
        if (dropStorage.IsAllowedItemStack(dragitem) && dragStorage.IsAllowedItemStack(dropitem))
        {
            ItemStorage.TrySwapItem(dragStorage, ref dragitem, dropStorage, ref dropitem);
        }
    }

    public virtual void InteractItem(ItemStorage dragStorage, ref ItemStack dragitem, ItemStorage dropStorage, ref ItemStack dropitem)
    {
        if (dragitem.definition is ICanInteract interact)
        {
            if (interact.CanInteractWith(dragitem, dropitem, GameManager.Instance.Player))
            {
                interact.InteractWith(dragitem, dropitem, GameManager.Instance.Player);
                ItemStorage.TwoStorageChange(dragStorage, dropStorage);
            }
        }
    }
}