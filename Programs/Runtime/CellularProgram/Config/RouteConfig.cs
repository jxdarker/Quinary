using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RouteConfig : ParamConfig
{
    private Route data;

    public override ParamType ParamType => ParamType.Routine;

    public Route GetRoute(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetRoute(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(Route));
            return default;
        }
    }
}
