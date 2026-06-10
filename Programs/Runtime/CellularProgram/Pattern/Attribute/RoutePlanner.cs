using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoutePlanner : PatternDefinition
{
    public override Route GetRoute(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var time = component.Configs["Time"] as NumberConfig;
        var vector = component.Configs["Vector"] as VectorConfig;
        return new Route() { Time = time.GetNumber(compiler, board, component, pos), Direction = vector.GetVector(compiler, board, component, pos) };
    }
}
