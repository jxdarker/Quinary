using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class Wait : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var t = (float)component.GetConfig<NumberConfig>("Time").GetNumber(compiler, board, component, pos);
            yield return new WaitForSeconds(t);
        }
    }
}