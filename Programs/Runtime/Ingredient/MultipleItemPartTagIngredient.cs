using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MultipleItemPartTagIngredient : RecipeIngredient
{
    public Sprite Icon;
    public Dictionary<ItemDefinition, PartDefinition> ItemPartPairs;

    public override bool Consume(ItemStorage storage, ItemStack itemStack)
    {
        storage.ConsumeItem(itemStack.definition, Amount);
        return true;
    }

    public override Sprite GetIcon()
    {
        return Icon;
    }

    public override bool Match(ItemStack itemStack)
    {
        return itemStack != null && ItemPartPairs.Keys.Any(key => key.name == itemStack.definition.name) && Amount >= itemStack.amount; //因為Addressables裡的Reference和直接給的Reference有可能不一樣
    }
}
