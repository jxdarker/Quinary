using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public abstract class PartRecipe : ShowInUIRecipe
{
    public RecipeIngredient ingredient;
    [ValueDropdown("GetPartDefinitionTypes")]
    public Type type;
    public ItemDefinition specificItem;
    private IEnumerable<Type> GetPartDefinitionTypes()
    {
        IEnumerable<Type> partDefinitionTypes = Assembly.GetAssembly(typeof(PartDefinition))
            .GetTypes()
            .Where(type => type.IsSubclassOf(typeof(PartDefinition)));

        return partDefinitionTypes;
    }
    protected bool IsStabilityAndMesatudeEnough(ItemStack stack, PartDefinition part, Type partType)
    {
        var modular = stack.definition as IModular;
        (int beforestability, int beforemesatude)  = modular.GetStabilityAndMesatude(stack);
        var parttag = stack.tags.GetPartTag(partType);
        var origincost = parttag?.GetSinglePartCost() ?? (0, 0);
        return beforestability - origincost.stability - part.StabilityCost >= 0 && beforemesatude - origincost.mesatude - part.MesatudeCost >= 0;
    }
    protected bool IsStabilityAndMesatudeEnough(ItemStack stack, Modification mod)
    {
        var modular = stack.definition as IModular;
        (int beforestability, int beforemesatude) = modular.GetStabilityAndMesatude(stack);
        return beforestability - mod.StabilityCost >= 0 && beforemesatude - mod.MesatudeCost >= 0;
    }
}
