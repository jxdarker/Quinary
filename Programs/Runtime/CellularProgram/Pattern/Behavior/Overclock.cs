using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * 超頻是指射速上升 還有降頻
 */
namespace Patterns
{
    public class Overclock : Behavior
    {
        public Effect OverclockEffect;
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var state = component.GetConfig<BooleanConfig>("State").GetBoolean(compiler, board, component, pos);
            if (state)
            {
                compiler.GetComponent<EffectableEntity>().AddEffect(Effect.GetEffect("Overclock"), 1, true);
            }
            else
            {
                compiler.GetComponent<EffectableEntity>().RemoveEffect(Effect.GetEffect("Overclock"));
            }
            yield break;
        }
    }
}