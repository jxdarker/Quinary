using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct SlotLootEntry : IWeighted
{
    public int Weight { get => weight; set => weight = value; }
    [ItemStack]
    [HorizontalGroup("B")]
    [HideLabel]
    public IProvider<ItemStack> Provider;
    [HorizontalGroup("B", 40)]
    [HideLabel]
    [SerializeField] private int weight;
}
