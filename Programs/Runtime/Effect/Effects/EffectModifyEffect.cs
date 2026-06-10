using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    public class EffectModifyEffect : Effect
    {
        public List<Effect> PreventEffects;
        public List<Effect> PauseCountdownEffects;

        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            instance.EffectCoroutine = gameObject.StartCoroutine(OnApply(gameObject));
        }
        public IEnumerator OnApply(EffectableEntity gameObject)
        {
            while (true)
            {
                foreach (var eff in PreventEffects)
                {
                    if (gameObject.HasEffect(eff)) gameObject.RemoveEffect(eff);
                }
                foreach (var eff in PauseCountdownEffects)
                {
                    if (gameObject.HasEffect(eff))
                    {
                        var index = gameObject.EffectList.FindIndex(x => x.effect == eff);
                        EffectInstance eff2 = gameObject.EffectList[index];
                        eff2.PauseCountdown = true;
                        gameObject.EffectList[index] = eff2;
                    }
                }
                yield return null;
            }
        }
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            foreach (var eff in PauseCountdownEffects)
            {
                if (gameObject.HasEffect(eff))
                {
                    var index = gameObject.EffectList.FindIndex(x => x.effect == eff);
                    EffectInstance eff2 = gameObject.EffectList[index];
                    eff2.PauseCountdown = false;
                    gameObject.EffectList[index] = eff2;
                }
            }
            gameObject.StopCoroutine(instance.EffectCoroutine);
        }
    }
}