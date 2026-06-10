using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VectorConfig : ParamConfig
{
    public Vector2 data;
    public override ParamType ParamType => ParamType.Vector;

    public Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetVector(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(Vector2));
            return default;
        }
    }
}
