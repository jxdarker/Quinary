using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RecipeIngredient
{
    public int Amount;
    public abstract Sprite GetIcon();
    public virtual string GetRequirementText() => "";
    public virtual int GetAmount() => Amount;
    public abstract bool Match(ItemStack itemStack);
    public abstract bool Consume(ItemStorage storage, ItemStack itemStack);
}
