using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Patterns
{
    public class Shoot : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var vector = component.GetConfig<VectorConfig>("Direction").GetVector(compiler, board, component, pos);
            var holding = compiler.GetComponent<PlayerInventory>().MainHoldingItem;
            if (holding.definition is IShootable def)
            {
                compiler.transform.rotation = vector.DirToQuat();
                var handler = compiler.transform.Find("ShootHandler").GetComponent<ShootHandler>();
                if (def.CanShoot(holding, compiler.gameObject))
                {
                    yield return new WaitUntil(() => holding.tags.GetCooldownTag() == null);
                    handler.SingleShoot();
                }
                else
                {
                    yield break;
                }
            }
            else compiler.ThrowMisuseBehaviorException(component, pos);
        }
    }
}