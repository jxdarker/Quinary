using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BooleanConfig : ParamConfig
{
    public bool data;

    public override ParamType ParamType => ParamType.Boolean;

    public bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetBoolean(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(bool));
            return default;
        }
    }
}
