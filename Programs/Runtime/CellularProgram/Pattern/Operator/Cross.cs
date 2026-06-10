using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cross : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input1 = component.Configs["Input1"] as NumberConfig;
        var input2 = component.Configs["Input2"] as NumberConfig;
        return input1.GetNumber(compiler, board, component, pos) * input2.GetNumber(compiler, board, component, pos);
    }
    public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input1 = component.Configs["Input1"] as ScaleConfig;
        var input2 = component.Configs["Input2"] as ScaleConfig;
        return input1.GetScale(compiler, board, component, pos) * input2.GetScale(compiler, board, component, pos);
    }
    public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var input1 = component.Configs["Input1"] as VectorConfig;
        var input2 = component.Configs["Input2"] as VectorConfig;

        Vector2 ontoVector = input2.GetVector(compiler, board, component, pos);

        float projectionLength = Vector2.Dot(input1.GetVector(compiler, board, component, pos), ontoVector.normalized);

        return ontoVector - ontoVector.normalized * projectionLength;
    }
}
