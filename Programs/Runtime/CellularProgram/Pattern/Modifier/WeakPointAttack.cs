using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace Patterns
{
    public class WeakPointAttack : Modifier, IHasChance
    {
        public override bool IsModifiablePattern(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            return true;
        }
        public override void BeforeFlowIn(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            if (!compiler.UpdatePower(-10)) return;

            var modifiers = Pattern.Get01Modifier(compiler, board, info.Pattern, info.Pos, "Chance");
            float percentage = 1f;
            if (modifiers.Count() != 0)
            {
                percentage = modifiers.First().info.Pattern.GetConfig<ScaleConfig>("Chance").data;
            }
            var finalPressure = Mathf.RoundToInt(10 * percentage);
            if (!compiler.UpdatePressure(finalPressure)) return;
            compiler.GetComponent<PlayerInventory>().MainHoldingItem.OnItemHit += AddEffect;
        }
        public override void AfterFlowOut(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            compiler.GetComponent<PlayerInventory>().MainHoldingItem.OnItemHit -= AddEffect;
        }
        private void AddEffect(ItemStack stack, GameObject hitter, Collider2D hitted)
        {
            hitted.GetComponent<EffectableEntity>().AddEffect(Effect.GetEffect("Stunned"), 2);
        }
    }
}