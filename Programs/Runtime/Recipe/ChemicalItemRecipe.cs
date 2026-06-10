using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChemicalItemRecipe : RecipeDefinition
{
    public RecipeIngredient[] Ingredients;
    public ItemDefinition Catalyst; //¤£·|®ø¯Ó
    public ItemDefinition Output;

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
