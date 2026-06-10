using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Patterns
{
    public class Focused : Behavior
    {
        public Effect FocusedEffect;
        public GameObject FocusedFeedback;
        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            if (!compiler.UpdatePower(-30)) yield break;
            if (!compiler.UpdatePressure(5)) yield break;

            Instantiate(FocusedFeedback, compiler.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.8f);
            compiler.GetComponent<EffectableEntity>().AddEffect(Effect.GetEffect("Focused"), 1, true);
        }
    }
}

