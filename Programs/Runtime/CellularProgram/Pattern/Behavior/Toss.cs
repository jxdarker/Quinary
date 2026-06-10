using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Patterns
{
    public class Toss : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            if (!compiler.UpdatePower(-5)) yield break;

            var vector = component.GetConfig<VectorConfig>("Position").GetVector(compiler, board, component, pos);
            var holding = compiler.GetComponent<PlayerInventory>().MainHoldingItem;
            if (holding.definition is ITossable def)
            {
                yield return def.Toss(holding, vector, compiler.gameObject);
            }
            else
            {
                compiler.ThrowMisuseBehaviorException(component, pos);
            }
        }
    }
}