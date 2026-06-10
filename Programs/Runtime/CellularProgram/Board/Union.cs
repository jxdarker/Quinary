using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Union
{
    public ParamType ParamType;
    public object Data;
    public Union(ParamType ParamType, object Data)
    {
        this.ParamType = ParamType;
        this.Data = Data;
    }

    public int? GetNumber()
    {
        return ParamType is ParamType.Number ? Data as int? : null;
    }
    public float? GetScale()
    {
        return ParamType is ParamType.Scale ? Data as float? : null;
    }
    public bool? GetBoolean()
    {
        return ParamType is ParamType.Boolean ? Data as bool? : null;
    }
    public Vector2? GetVector()
    {
        return ParamType is ParamType.Vector ? Data as Vector2? : null;
    }
    public Target? GetTarget()
    {
        return ParamType is ParamType.Target ? Data as Target? : null;
    }
    public void Set(object Data)
    {
        this.Data = Data;

        ParamType = Data switch
        {
            int => ParamType.Number,
            float => ParamType.Scale,
            bool => ParamType.Boolean,
            Vector2 => ParamType.Vector,
            Target => ParamType.Target
        };
    }
}
