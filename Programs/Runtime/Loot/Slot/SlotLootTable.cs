using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;

[CreateAssetMenu]
public class SlotLootTable : SerializedScriptableObject, IProvider<ItemStack>
{
    [TableList(AlwaysExpanded = true)]
    public List<SlotLootEntry> entries;
    public void SpawnLootItemStorage(ItemStorage storage)
    {
        int total = entries.TotalWeight();
        for (int i = 0; i < storage.Items.GetLength(0); i++)
        {
            for (int j = 0; j < storage.Items.GetLength(1); j++)
            {
                SpawnLootSingleSlot(ref storage.Items[i, j], total);
            }
        }

        void SpawnLootSingleSlot(ref ItemStack stack, int totalweight)
        {
            int RandomWeight = Random.Range(1, totalweight);

            var index = entries.IndexOfNearestWeight(RandomWeight);
            stack = entries[index].Provider?.Get();
        }
    }
    public ItemStack SpawnSingleLoot()
    {
        return entries.GetRandomSingle().Provider?.Get();
    }
    public ItemStack Get()
    {
        return SpawnSingleLoot();
    }
}
