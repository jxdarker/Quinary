using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class Modification : SerializedScriptableObject
{
    [PreviewField, HorizontalGroup("A", 0.2f)]
    public Sprite Icon;
    [ValueDropdown("GetPartDefinitionTypes")]
    public Type AvailablePart;
    public int StabilityCost;
    public int MesatudeCost;

    private IEnumerable<Type> GetPartDefinitionTypes()
    {
        IEnumerable<Type> partDefinitionTypes = Assembly.GetAssembly(typeof(PartDefinition))
            .GetTypes() 
            .Where(type => type.IsSubclassOf(typeof(PartDefinition)));

        return partDefinitionTypes;
    }
}
