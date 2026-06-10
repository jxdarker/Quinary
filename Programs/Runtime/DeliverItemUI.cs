using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ZetanStudio.DialogueSystem;

public class DeliverUI : BaseUI, IItemStorageUI
{
    public ItemStorageUI StorageUI;
    public DialogueHandler Handler;
    private void Start()
    {
        StorageUI.SetStorage(Facility.GetComponent<StorageFacility>().storage[0]); 
    }
    public ref ItemStack GetItemSlot(string slotName)
    {
        return ref StorageUI.storage.Items[0, 0];
    }
}