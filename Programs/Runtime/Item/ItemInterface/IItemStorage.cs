using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IItemStorage
{
    public ItemStorage GetItemStorage(ItemStack stack);
}
