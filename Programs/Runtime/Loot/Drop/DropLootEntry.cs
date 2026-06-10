using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

public struct DropLootEntry
{
    public IProvider<ItemStack> Provider;
    [Range(0.0f, 1.0f)]
    public float Chance;
}
