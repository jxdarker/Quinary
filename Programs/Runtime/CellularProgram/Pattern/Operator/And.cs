using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class And : PatternDefinition
{
    public override bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input1 = component.Configs["Input1"] as BooleanConfig;
        var input2 = component.Configs["Input2"] as BooleanConfig;
        return input1.GetBoolean(compiler, board, component, pos) & input2.GetBoolean(compiler, board, component, pos);
    }
}
