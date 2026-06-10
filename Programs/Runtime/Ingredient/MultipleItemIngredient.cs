using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class MultipleItemIngredient : RecipeIngredient
{
    public Sprite Icon;
    public ItemDefinition[] Items;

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
        return itemStack != null && Items.Select(x => x.name).Contains(itemStack.definition.name) && Amount >= itemStack.amount; //因為Addressables裡的Reference和直接給的Reference有可能不一樣
    }
}
