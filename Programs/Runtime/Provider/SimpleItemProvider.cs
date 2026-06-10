using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct SimpleItemProvider : IProvider<ItemStack>
{
    [PreviewField(alignment: ObjectFieldAlignment.Left)]
    [HorizontalGroup("A",width:0.3f)]
    [HideLabel]
    public ItemDefinition definition;

    [Range(0, 10)]
    [HorizontalGroup("A")]
    [HideLabel]
    public int Amount;
    public ItemStack Get()
    {
        return new ItemStack(definition, Amount);
    }
}
