using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterialPart : PartDefinition
{
    public override bool IsMaterialPart => true;
    public override Sprite GetPartIcon(ItemDefinition item, ItemDefinition material = null)
    {
        return Icon;
    }
}
