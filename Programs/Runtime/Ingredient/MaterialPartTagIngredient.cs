using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialPartTagIngredient : RecipeIngredient
{
    public Sprite Icon;
    public MaterialType type;
    public PartDefinition Part;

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
        var lbl = itemStack?.definition?.ItemLabels?.GetMaterialLabel();
        return lbl != null && type.HasFlag(lbl.type) && Amount <= itemStack.amount;
    }
}
