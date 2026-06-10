using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reciprocal : PatternDefinition
{
    public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input = component.Configs["Input"] as ScaleConfig;
        return 1 / input.GetScale(compiler, board, component, pos);
    }
}
