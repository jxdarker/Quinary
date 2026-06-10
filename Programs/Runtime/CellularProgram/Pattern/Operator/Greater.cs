using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Greater : PatternDefinition
{
    public override bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        if (component.Configs["Input1"] is NumberConfig)
        {
            var input1 = component.Configs["Input1"] as NumberConfig;
            var input2 = component.Configs["Input2"] as NumberConfig;
            return input1.GetNumber(compiler, board, component, pos) > input2.GetNumber(compiler, board, component, pos);
        }
        else
        {
            var input1 = component.Configs["Input1"] as ScaleConfig;
            var input2 = component.Configs["Input2"] as ScaleConfig;
            return input1.GetScale(compiler, board, component, pos) > input2.GetScale(compiler, board, component, pos);
        }
    }
}
