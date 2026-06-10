using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullStorageUI : BaseUI
{
    public ItemStorageUI StorageUI;
    void Start()
    {
        StorageUI.SetStorage(Facility.GetComponent<StorageFacility>().storage[0]);
    }
}
