using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Patterns
{
    public class End : Processor
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            compiler.EndFlow();
            yield break;
        }
    }
}