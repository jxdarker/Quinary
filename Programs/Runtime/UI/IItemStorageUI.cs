using UnityEngine;

public interface IItemStorageUI
{
    public ref ItemStack GetItemSlot(string slotName);
}
