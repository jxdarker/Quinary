using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ShowInUIRecipe : RecipeDefinition
{
    public virtual Sprite GetRecipeIcon() => null;
    public virtual string GetNameLocalizationTable() => "RecipeName";
    public virtual string GetUnlocalizedNameKey() => name;
    public virtual string GetUnlocalizedDescKey() => name;
}