using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChemicalFluidRecipe : RecipeDefinition
{
    public RecipeIngredient[] Ingredients;
    public ItemDefinition Catalyst; //¤£·|®ø¯Ó
    public FluidDefinition Output;

    public int Amount;
    public float RecipeTime;

    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        throw new System.NotImplementedException();
    }

    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        throw new System.NotImplementedException();
    }
}
