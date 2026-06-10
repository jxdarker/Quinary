using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorageTag : ItemTag
{
    public ItemStorage Storage;
    public StorageTag()
    {

    }
    public StorageTag(int size, ItemContainerFilterType whitelist, ItemContainerFilterType blacklist)
    {
        Storage = new(new Vector2Int(size, 5), whitelist, blacklist);
    }
}
