using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class SimplePart : PartDefinition
{
    public override Sprite GetPartIcon(ItemDefinition item, ItemDefinition material = null)
    {
        return Icon;
    }
}
