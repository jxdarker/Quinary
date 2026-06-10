using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class Punch : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var vector = component.GetConfig<VectorConfig>("Direction").GetVector(compiler, board, component, pos);
            var stack = compiler.GetComponent<PlayerInventory>().Arms;
            var arms = stack.definition as Arms;

            if (!compiler.UpdatePower(-5)) yield break;

            compiler.transform.rotation = vector.DirToQuat();
            compiler.GetComponent<ActionEntity>().TryStartAction(arms.Punch(stack, compiler.gameObject));
            yield return new WaitUntil(() => compiler.GetComponent<ActionEntity>().ProceedingActionCoroutine == null);
        }
    }
}