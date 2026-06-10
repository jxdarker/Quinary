using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RecipeDefinition : SerializedScriptableObject
{
    public abstract bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false);
    public abstract bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false);
    public virtual bool IsValid(ICraftStation CraftStation, GameObject ui)
    {
        return true;
    }
}
