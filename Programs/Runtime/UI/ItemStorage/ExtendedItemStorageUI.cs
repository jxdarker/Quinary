using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExtendedItemStorageUI : ItemStorageUI
{
    public override void UpdateSlots()
    {
        for (int j = 0; j < 4; j++)//°ª
        {
            for (int i = 0; i < 5; i++) //¼e
            {
                var index = PosToIndex(i, j);
                var slot = ItemList.GetChild(index).gameObject.GetComponent<ItemSlot>();
                slot.UpdateDisplay(j < storage.Items.GetLength(0) ? storage.Items[j, i] : null);
            }
        }
    }
    public override void SetStorage(ItemStorage storage)
    {
        if (this.storage != null) storage.OnStorageChange -= UpdateSlots;

        this.storage = storage;

        for (int j = 0; j < 4; j++)
        {
            for (int i = 0; i < 5; i++)
            {
                var index = PosToIndex(i, j);
                var slot = ItemList.GetChild(index).gameObject.GetComponent<ItemSlot>();
                slot.ui = this;
                slot.CanInteract = j < storage.Items.GetLength(0);
            }
        }

        storage.OnStorageChange += UpdateSlots;
        UpdateSlots();
    }

}
