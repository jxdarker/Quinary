using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MousePoint : PatternDefinition
{
    public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var mousePosition = Input.mousePosition;
        var worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        var dif = worldPosition - compiler.transform.position;
        var direction = new Vector2(dif.x, dif.y);
        return direction;
    }
}
