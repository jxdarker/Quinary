using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class AddModificationRecipe : PartRecipe
{
    public Modification modification;
    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var item = CraftStation.GetStorage(0).Items[0, 0];
        var input = CraftStation.GetStorage(1);
        var modular = item.definition as IModular;
        modular.AddModification(item, modification);

        if (!ignoredinput)
        {
            ingredient.Consume(input, input.Items[0, 0]);
        }
        ItemStorage.StorageChange(CraftStation.GetStorage(0));
        return true;
    }
    public override string GetUnlocalizedNameKey() => modification.name;
    public override string GetUnlocalizedDescKey() => modification.name;
    public override string GetNameLocalizationTable() => "ModificationName";
    public override Sprite GetRecipeIcon() => modification.Icon;


    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var item = CraftStation.GetStorage(0).Items[0, 0];
        if (ignoredinput)
        {
            return true;
        }
        else
        {
            return ingredient.Match(item) && IsStabilityAndMesatudeEnough(item, modification);
        }
    }
}
