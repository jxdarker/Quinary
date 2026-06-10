using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropLootTable : SerializedScriptableObject
{
    [MinMaxSlider(0, 10)]
    public Vector2Int LootCountLimit;
    [TableList()]
    public List<DropLootEntry> entries = new();
    public List<ItemStack> SpawnLoot()
    {
        List<ItemStack> list = new();
        foreach (var entry in RandomUtilities.GetRandomCombination(entries, Random.Range(LootCountLimit.x, LootCountLimit.y + 1)))
        {
            var rand = Random.Range(0f, 1f);
            var result = entry.Provider.Get();
            if (result != null && entry.Chance > rand) list.Add(result);
        }
        return list;
    }
}
