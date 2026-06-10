using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct RandomAmountProvider : IProvider<ItemStack>
{
    [PreviewField(alignment: ObjectFieldAlignment.Left)]
    [HorizontalGroup("A", width: 0.3f)]
    [HideLabel]
    public ItemDefinition definition;

    [MinMaxSlider(0, 10)]
    [HorizontalGroup("A")]
    [HideLabel]
    public Vector2Int Amount;
    public ItemStack Get()
    {
        var amount = Random.Range(Amount.x, Amount.y);
        return amount <= 0 ? null : new ItemStack(definition, amount);
    }
}
