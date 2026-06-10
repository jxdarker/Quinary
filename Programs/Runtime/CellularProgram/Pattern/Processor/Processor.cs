using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public abstract class Processor : PatternDefinition, IProcessor
    {
        public virtual IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            yield break;
        }
    }

}