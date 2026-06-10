using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
namespace Patterns
{
    public class CircularToss : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            if (!compiler.UpdatePower(-20)) yield break;
            if (!compiler.UpdatePressure(2)) yield break;

            var vector = (component.Configs["Position"] as VectorConfig).GetVector(compiler, board, component, pos);
            var angle = (component.Configs["DeltaAngle"] as NumberConfig).GetNumber(compiler, board, component, pos);
            var amount = (component.Configs["Amount"] as NumberConfig).GetNumber(compiler, board, component, pos);

            var holding = compiler.GetComponent<PlayerInventory>().MainHoldingItem;

            if (holding.definition is ITossable def)
            {
                yield return def.CircularToss(holding, vector, compiler.gameObject, angle, amount);
            }
            else
            {
                compiler.ThrowMisuseBehaviorException(component, pos);
            }
        }

    }
}