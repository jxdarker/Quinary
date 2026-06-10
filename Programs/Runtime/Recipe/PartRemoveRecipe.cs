using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class PartRemoveRecipe : PartRecipe
{
    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var item = CraftStation.GetStorage(0).Items[0, 0];
        var modular = item.definition as IModular;
        modular.RemovePart(item, type);

        ItemStorage.StorageChange(CraftStation.GetStorage(0));
        return true;
    }

    public override Sprite GetRecipeIcon()
    {
        return Addressables.LoadAssetAsync<Sprite>("PartRecipeIcon[Remove]").WaitForCompletion();
    }

    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        var type = ui.GetComponent<LatheUI>().PartUI.NowFocusPart.type;
        var item = CraftStation.GetStorage(0).Items[0, 0];
        return this.type == type && item.tags.GetPartTag(type) != null;
    }
    public override string GetUnlocalizedNameKey() => "Remove";
    public override string GetNameLocalizationTable() => "RecipeName";
    public override string GetUnlocalizedDescKey() => "Remove";
}
