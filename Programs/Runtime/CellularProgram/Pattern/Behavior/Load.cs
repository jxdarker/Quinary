using System.Collections;
using UnityEngine;

namespace Patterns
{
    public class Load : Behavior
    {
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var shootablestack = component.Configs.Get<ItemConfig>("NeedAmmo").stack;
            var ammostack = component.Configs.Get<ItemConfig>("Ammo").stack;
            if (ammostack.definition is Ammo ammo && shootablestack.definition is INeedAmmo shootable)
            {
                ammo.Load(shootablestack, ammostack, compiler.gameObject);
                yield return new WaitForSeconds(0.1f);
            }
            yield break;
        }
    }
}