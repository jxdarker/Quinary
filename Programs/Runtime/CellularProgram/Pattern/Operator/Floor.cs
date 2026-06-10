using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Floor : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as ScaleConfig;
        return Mathf.FloorToInt(input.GetScale(compiler, board, component, pos));
    }
}
