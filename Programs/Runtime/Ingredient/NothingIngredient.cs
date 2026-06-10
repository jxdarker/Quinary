using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NothingIngredient : RecipeIngredient
{
    public override bool Consume(ItemStorage storage, ItemStack itemStack)
    {
        return true;
    }

    public override Sprite GetIcon()
    {
        return null;
    }

    public override bool Match(ItemStack itemStack)
    {
        return itemStack == null;
    }

}
