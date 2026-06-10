using Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class Robofunctor : Behavior
    {
        public RobofunctorModification robofunctorModification;
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var state = component.GetConfig<BooleanConfig>("State").GetBoolean(compiler, board, component, pos);
            if (compiler.GetComponent<PlayerInventory>().Core.tags.GetPartTag<Soul>().modifications.Contains(robofunctorModification) || compiler.GetComponent<PlayerInventory>().Head.tags.GetPartTag<RobofunctorInterface>().modifications.Contains(robofunctorModification))
            {
                if (state)
                {
                    robofunctorModification.DisableRobofunctor(compiler.GetComponent<EffectableEntity>());
                }
                else
                {
                    robofunctorModification.EnableRobofunctor(compiler.GetComponent<EffectableEntity>());
                }
            }
            yield break;
        }
    }
}