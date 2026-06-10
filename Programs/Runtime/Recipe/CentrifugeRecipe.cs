using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CentrifugeRecipe : RecipeDefinition
{
    public bool IsFreezer; //不是的話就是在Distiller
    public RecipeIngredient Input;
    public ICentrifugeOutput[] Output;

    public float RecipeTime;

    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        throw new System.NotImplementedException();
    }
    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        throw new System.NotImplementedException();
    }

    private class ItemOutput: ICentrifugeOutput
    {
        public ItemDefinition itemDefinition;
        public int Amount;
    }
    private class FluidOutput: ICentrifugeOutput
    {
        public FluidDefinition itemDefinition;
        public int Amount;
    }
    public interface ICentrifugeOutput
    {

    }
}