using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Absolute : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as NumberConfig;
        return Mathf.Abs(input.GetNumber(compiler, board, component, pos));
    }

    public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        if (component.Configs["Input"] is ScaleConfig)
        {
            var input = component.Configs["Input"] as ScaleConfig;
            return Mathf.Abs(input.GetScale(compiler, board, component, pos));
        }
        else
        {
            var input = component.Configs["Input"] as VectorConfig;
            return input.GetVector(compiler, board, component, pos).magnitude;
        }
    }
}
