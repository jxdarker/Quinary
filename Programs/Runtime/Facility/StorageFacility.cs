using DunGen;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorageFacility : SerializedMonoBehaviour, IKeySpawnable, ICraftStation
{
    [OdinSerialize]
    public ItemStorage[] storage;

    public ItemStorage GetStorage(int index) => storage[index];
    public void OnPlace(Tile tile)
    {
        var room = tile.gameObject.GetComponent<KeySpawnableRoom>();
        if (room)
        {
            room.spawnables.Add(this);
        }
    }

    public void OnDistributeKey(int password)
    {
        var stack = new ItemStack(ItemDefinition.Get("KeyCard"), 1);
        stack.tags.Add(new KeyTag(password));
        var row = storage[0].Items.GetLength(0);
        var column = storage[0].Items.GetLength(1);
        storage[0].Items[Random.Range(0, row), Random.Range(0, column)] = stack;
    }
    public GameObject GetFacility() => gameObject;
}
