using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    public class PersistentDamageEffect : Effect
    {
        public float DamageTime;
        public DamageSource Source;
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            instance.EffectCoroutine = gameObject.StartCoroutine(OnApply(gameObject));
        }

        protected IEnumerator OnApply(EffectableEntity gameObject)
        {
            float counter = 0;
            while (true)
            {
                if (counter >= DamageTime)
                {
                    gameObject.GetComponent<HealthEntity>().Damage(Source);
                    counter = 0;
                }
                counter += Time.fixedDeltaTime;
                yield return null;
            }
        }
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            gameObject.StopCoroutine(instance.EffectCoroutine);
        }
    }
}