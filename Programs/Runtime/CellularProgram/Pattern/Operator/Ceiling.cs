using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ceiling : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as ScaleConfig;
        return Mathf.CeilToInt(input.GetScale(compiler, board, component, pos));
    }
}
