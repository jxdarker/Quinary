using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class RotateFacing : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var angle = component.GetConfig<NumberConfig>("Angle").GetNumber(compiler, board, component, pos);
            compiler.gameObject.Rotate(angle);
            yield return null;
        }
    }
}