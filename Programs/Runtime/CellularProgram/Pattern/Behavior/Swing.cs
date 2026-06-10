using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Patterns
{
    public class Swing : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var vector = component.GetConfig<VectorConfig>("Direction").GetVector(compiler, board, component, pos);
            var holding = compiler.GetComponent<PlayerInventory>().MainHoldingItem;
            if (holding.definition is ISwingable def)
            {
                if (!compiler.UpdatePower(-5)) yield break;

                compiler.transform.rotation = vector.DirToQuat();
                yield return def.Swing(holding, compiler.gameObject);
            }
            else compiler.ThrowMisuseBehaviorException(component, pos);
        }
    }
}