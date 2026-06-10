using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum ItemCategory
{
    PrimaryIngredient = 1,
    Part = 2,
    Consumable = 4,
    Placeable = 8,
    Artifact = 16,
    SecondaryIngredient = 32,
    Fluid = 64,
}
