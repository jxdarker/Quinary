using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dot : PatternDefinition
{
    public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        if (component.Configs["Input1"] is ScaleConfig)
        {
            var input1 = component.Configs["Input1"] as ScaleConfig;
            var input2 = component.Configs["Input2"] as VectorConfig;
            return input1.GetScale(compiler, board, component, pos) * input2.GetVector(compiler, board, component, pos);
        }
        else
        {
            var input1 = component.Configs["Input1"] as VectorConfig;
            var input2 = component.Configs["Input2"] as VectorConfig;

            Vector2 ontoVectorNormalized = input2.GetVector(compiler, board, component, pos).normalized;

            float projectionLength = Vector2.Dot(input1.GetVector(compiler, board, component, pos), ontoVectorNormalized);

            return ontoVectorNormalized * projectionLength;
        }
    }
}
