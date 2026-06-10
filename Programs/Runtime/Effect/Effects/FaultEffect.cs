using System.Collections;
using UnityEngine;
using static EffectInstance;

public class FaultEffect : Effect
{
    public float FaultGenInterval;
    public float GenChance;
    public Fault FaultPattern;
    public bool CanOverwritePattern;
    public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
    {
        instance.handler = new FaultHandler(gameObject, this, instance);
    }
    public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
    {
        gameObject.StopCoroutine(instance.EffectCoroutine);
    }

    private class FaultHandler : EffectHandler
    {
        public FaultHandler(EffectableEntity gameObject, FaultEffect effect, EffectInstance instance) : base(instance)
        {
            instance.EffectCoroutine = gameObject.StartCoroutine(TryAddFault(gameObject, effect));
        }

        public IEnumerator TryAddFault(EffectableEntity gameObject, FaultEffect effect)
        {
            float time = 0;
            while (true)
            {
                if (time >= effect.FaultGenInterval)
                {
                    if (effect.GenChance > Random.Range(0f, 1f))
                    {
                        gameObject.GetComponent<PlayerCellularCompiler>().AddFaultToRandomPosition(effect.FaultPattern);
                        time = 0;
                    }
                }
                time += Time.fixedDeltaTime;
                yield return null;
            }
        }
    }
}
