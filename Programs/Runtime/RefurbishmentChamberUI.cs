using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RefurbishmentChamberUI : LatheUI
{
    private int _index; 
    protected override void Start()
    {
        base.Start();
        _index = 2;
        ItemStorage.Items[0, 0] = User.GetComponent<PlayerInventory>().EquipmentStorage.Items[0, _index];
        transform.Find("Item").GetComponent<ItemStorageUI>().UpdateSlots();
        ItemChange();
    }
    protected override void OnDestroy()
    {
        base.OnDestroy();
        _index = 0;
        ItemStorage.Items[0, 0] = null;
    }
    public void OnSwitchItem(bool isUp)
    {
        _index = 2 + (isUp?_index + 3: _index + 1) % 4;

        ItemStorage.Items[0, 0] = User.GetComponent<PlayerInventory>().EquipmentStorage.Items[0, _index];
        transform.Find("Item").GetComponent<ItemStorageUI>().UpdateSlots();
        ItemChange();
    }
}
