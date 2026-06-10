using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemStorageUI : BaseUI
{
    public Transform ItemList;
    public ItemStorage storage;

    void OnDestroy()
    {
        if(storage != null) storage.OnStorageChange -= UpdateSlots;
    }
    public virtual void UpdateSlots()
    {
        for (int j = 0; j < storage.Items.GetLength(0); j++)
        {
            for (int i = 0; i < storage.Items.GetLength(1); i++)
            {
                var index = PosToIndex(i, j);
                if (ItemList.childCount > index)
                {
                    var slot = ItemList.GetChild(PosToIndex(i, j)).gameObject.GetComponent<ItemSlot>();
                    slot.UpdateDisplay(storage.Items[j, i]);
                }
                else goto end;
            }
        }
        end:;

    }
    public virtual void SetStorage(ItemStorage storage)
    {
        if (this.storage != null) storage.OnStorageChange -= UpdateSlots;

        this.storage = storage;

        for (int j = 0; j < storage.Items.GetLength(0); j++)
        {
            for (int i = 0; i < storage.Items.GetLength(1); i++)
            {
                var index = PosToIndex(i, j);
                if (ItemList.childCount > index) ItemList.GetChild(index).gameObject.GetComponent<ItemSlot>().ui = this;
                else goto end;
            }
        }
        end:

        storage.OnStorageChange += UpdateSlots;
        UpdateSlots();
    }

    public int PosToIndex(int x, int y) => x + y * storage.Items.GetLength(1);
    public (int x,int y) IndexToPos(int index) => (index / storage.Items.GetLength(1), index % storage.Items.GetLength(1));
}
