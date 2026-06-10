using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberConfig : ParamConfig
{
    public int data;

    public override ParamType ParamType => ParamType.Number;

    public int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetNumber(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(int));
            return default;
        }
    }
}
