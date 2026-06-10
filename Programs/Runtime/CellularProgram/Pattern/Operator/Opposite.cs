using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Opposite : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as NumberConfig;
        return -input.GetNumber(compiler, board, component, pos);
    }
    public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as ScaleConfig;
        return -input.GetScale(compiler, board, component, pos);
    }
    public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as VectorConfig;
        return -input.GetVector(compiler, board, component, pos);
    }
    public override bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as BooleanConfig;
        return !input.GetBoolean(compiler, board, component, pos);
    }
}
