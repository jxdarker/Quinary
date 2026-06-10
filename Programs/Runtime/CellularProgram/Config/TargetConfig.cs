using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetConfig : ParamConfig
{
    public Target data;

    public override ParamType ParamType => ParamType.Target;

    public Target GetTarget(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var p = board.Patterns.GetPatternOnPort(pos, port);
        if (port == PortEnum.Self) return data;
        else if (p != null) return p.Definition.GetTarget(compiler, board, component, pos);
        else
        {
            compiler.ThrowNullDataException(component, pos, typeof(Target));
            return default;
        }
    }
}
