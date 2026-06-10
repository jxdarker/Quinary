using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlefTarget : PatternDefinition
{
    public override Target GetTarget(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        return new Target() { gameObject = compiler.gameObject };
    }
}
