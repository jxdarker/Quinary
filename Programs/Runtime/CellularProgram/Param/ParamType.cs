using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Linq;
using System;

public enum ParamType
{
    Number,
    Vector,
    Boolean,
    Target,
    Routine,
    Scale
}
public static class ParamTypeExtensions
{
    public static Type GetParamType(this ParamType p)
    {
        return p switch
        {
            ParamType.Number => typeof(int),
            ParamType.Vector => typeof(Vector2),
            ParamType.Boolean => typeof(bool),
            ParamType.Target => typeof(Target),
            ParamType.Scale => typeof(float),
            _ => null
        };
    }
}