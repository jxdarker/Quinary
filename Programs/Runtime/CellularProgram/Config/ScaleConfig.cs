using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleConfig : ParamConfig
{
    public float data;

    public override ParamType ParamType => ParamType.Scale;

    public float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetScale(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(float));
            return default;
        }
    }
}
