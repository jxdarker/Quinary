using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class MaterialIngredient : RecipeIngredient
{
    public Sprite Icon;
    public MaterialType type;
    [MinMaxSlider(1, 10)]
    public Vector2Int Hardness = new(1, 10);
    [MinMaxSlider(1, 10)]
    public Vector2Int Toughness = new(1, 10);
    [MinMaxSlider(1, 10)]
    public Vector2Int Density = new(1, 10);
    public List<ItemDefinition> WhitelistItems = new(); //即使MaterialType不行 也可以放的Item

    public override bool Consume(ItemStorage storage, ItemStack itemStack)
    {
        storage.ConsumeItem(itemStack.definition, Amount);
        return true;
    }

    public override Sprite GetIcon()
    {
        return Icon ?? type.GetIcon();
    }
    public override string GetRequirementText()
    {
        var txt = "";
        txt += (Hardness.x, Hardness.y) switch 
        {
            (1, 10) => "",
            (> 1, 10) => $"<color=red>{Hardness.x}+</color>\n",
            (1, <10) => $"<color=red>{Hardness.y}-</color>\n",
            _ => $"<color=red>{Hardness.x}~{Hardness.y}</color>\n",
        };
        txt += (Toughness.x, Toughness.y) switch
        {
            (1, 10) => "",
            ( > 1, 10) => $"<color=lime>{Toughness.x}+</color>\n",
            (1, < 10) => $"<color=lime>{Toughness.y}-</color>\n",
            _ => $"<color=lime>{Toughness.x}~{Toughness.y}</color>\n",
        }; txt += (Density.x, Density.y) switch
        {
            (1, 10) => "",
            ( > 1, 10) => $"<color=cyan>{Density.x}+</color>\n",
            (1, < 10) => $"<color=cyan>{Density.y}-</color>\n",
            _ => $"<color=cyan>{Density.x}~{Density.y}</color>\n",
        };
        return txt;
    }

    public override bool Match(ItemStack itemStack)
    {
        var ml = itemStack?.definition?.ItemLabels?.GetMaterialLabel();
        if (ml != null && type.HasFlag(ml.type) && Amount <= itemStack.amount)
        {
            return ml.Hardness <= Hardness.y && ml.Hardness >= Hardness.x && ml.Toughness <= Toughness.y && ml.Toughness >= Toughness.x && ml.Density <= Density.y && ml.Density >= Density.x;
        }
        else return false;
    }
}
