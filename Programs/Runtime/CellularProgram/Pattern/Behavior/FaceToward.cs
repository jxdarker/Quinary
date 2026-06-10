using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class FaceToward : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var vector = component.GetConfig<VectorConfig>("Direction").GetVector(compiler, board, component, pos);
            compiler.gameObject.transform.rotation = vector.DirToQuat();
            yield return null;
        }
    }
}
