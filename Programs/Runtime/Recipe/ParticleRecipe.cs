using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleRecipe : RecipeDefinition
{
    public RecipeIngredient[] Ingredients;
    public ItemDefinition[] Outputs;

    public int Power;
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
