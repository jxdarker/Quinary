using UnityEngine;

public class PartChangeRecipe : PartRecipe
{
    public PartDefinition part;
    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var item = CraftStation.GetStorage(0).Items[0, 0];
        var input = CraftStation.GetStorage(1).Items[0, 0];
        var modular = item.definition as IModular;
        modular.ChangePart(item, type, part, part.IsMaterialPart ? input.definition : null);

        if (!ignoredinput)
        {
            ingredient.Consume(CraftStation.GetStorage(1), input);
        }

        ItemStorage.StorageChange(CraftStation.GetStorage(0));
        return true;
    }

    public override string GetUnlocalizedNameKey() => part.name;
    public override string GetUnlocalizedDescKey() => part.name;
    public override string GetNameLocalizationTable() => "PartName";
    public override Sprite GetRecipeIcon()
    {
        return part.Icon;
    }

    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var type = ui.GetComponent<LatheUI>().PartUI.NowFocusPart.type;
        var item = CraftStation.GetStorage(1).Items[0, 0];
        
        if (ignoredinput && ingredient is not MaterialIngredient)
        {
            return true;
        }
        else
        {
            return this.type == type && ingredient.Match(item) && IsStabilityAndMesatudeEnough(item, part, this.type);
        }
    }
}
