using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class AssemblingRecipe : AbstractAssemblingRecipe
{
    public ItemDefinition Output;
    public int Amount;
    public override void OnCraft(ICraftStation CraftStation, GameObject ui)
    {
        CraftStation.GetStorage(1).AddItem(new ItemStack(Output, Amount));
    }
    public override Sprite GetIcon()
    {
        return Output.GetDefaultIcon();
    }
    public override int GetAmount()
    {
        return Amount;
    }
}
