using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Patterns
{
    public class LinearToss : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            if (!compiler.UpdatePower(-20)) yield break;
            if (!compiler.UpdatePressure(2)) yield break;

            var vector = (component.Configs["Position"] as VectorConfig).GetVector(compiler, board, component, pos);
            var distance = (component.Configs["DeltaDistance"] as NumberConfig).GetNumber(compiler, board, component, pos);
            var amount = (component.Configs["Amount"] as NumberConfig).GetNumber(compiler, board, component, pos);

            var holding = compiler.GetComponent<PlayerInventory>().MainHoldingItem;
            if (holding.definition is ITossable def)
            {
                yield return def.LinearToss(holding, vector, compiler.gameObject, distance, amount);
            }
            else
            {
                compiler.ThrowMisuseBehaviorException(component, pos);
            }
        }

    }
}