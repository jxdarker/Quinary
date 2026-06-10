using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TrashBinSlot : MonoBehaviour, IDropHandler
{
    public MMF_Player DestroyFeedback;
    public virtual void OnDrop(PointerEventData eventData)
    {
        var itemSlot = eventData.pointerDrag?.GetComponent<ItemSlot>();

        if (itemSlot != null)
        {
            var dragStorage = itemSlot.ui.storage;
            var dragIndex = itemSlot.ui.IndexToPos(eventData.pointerDrag.transform.GetSiblingIndex());
            dragStorage.SetItem(null, (dragIndex.x, dragIndex.y), true);
            DestroyFeedback.PlayFeedbacks();
        }
    }
}
