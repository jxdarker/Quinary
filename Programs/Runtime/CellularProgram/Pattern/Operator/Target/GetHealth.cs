using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetHealth : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var target = component.Configs["Target"] as TargetConfig;
        return target.GetTarget(compiler, board, component, pos).gameObject.GetComponent<HealthEntity>().Health;
    }
}
