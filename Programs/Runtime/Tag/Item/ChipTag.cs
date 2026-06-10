using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class ChipTag : ItemTag
{
    [HideInInspector]
    public Pattern[,] Patterns = new Pattern[16, 16];
    public Dictionary<SpecifiedColor, Union> Unions = new() { 
        { SpecifiedColor.Blue, new(ParamType.Number, 0) },
        { SpecifiedColor.Cyan, new(ParamType.Number, 0) },
        { SpecifiedColor.Green, new(ParamType.Number, 0) },
        { SpecifiedColor.Magenta, new(ParamType.Number, 0) },
        { SpecifiedColor.Orange, new(ParamType.Number, 0) },
        { SpecifiedColor.Red, new(ParamType.Number, 0) },
        { SpecifiedColor.Violet, new(ParamType.Number, 0) },
        { SpecifiedColor.Yellow, new(ParamType.Number, 0) },
    };
}
