using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemIngredient : RecipeIngredient
{
    public ItemDefinition Item;

    public override bool Consume(ItemStorage storage, ItemStack itemStack)
    {
        storage.ConsumeItem(Item, Amount);
        return true;
    }

    public override Sprite GetIcon()
    {
        return Item.GetDefaultIcon();
    }

    public override bool Match(ItemStack itemStack)
    {
        return itemStack != null && Item.name == itemStack.definition.name && Amount >= itemStack.amount; //因為Addressables裡的Reference和直接給的Reference有可能不一樣
    }

}
