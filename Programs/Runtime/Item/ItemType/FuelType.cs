using System;
using UnityEngine;

[Flags]
public enum FuelType
{
    Food = 0, //食物算這一類
    Solid = 1,
    Fluid = 2,
    Biomatter = 4,
    Nuclear = 8,
    Antimatter = 16
}
