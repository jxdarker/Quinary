using System;
using UnityEngine;
using static EffectInstance;

public class Drowsy : Effect
{
    public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
    {
        instance.handler = new DrowsyHandler(instance);
        gameObject.GetComponent<HealthEntity>().OnDamage += ((DrowsyHandler)instance.handler).OnDamage;
        PlayMakerFSM.BroadcastEvent("OnEnterDream");
    }
    public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
    {
        gameObject.GetComponent<HealthEntity>().OnDamage -= ((DrowsyHandler)instance.handler).OnDamage;
        PlayMakerFSM.BroadcastEvent("OnWakeUp");
    }
    private class DrowsyHandler : EffectHandler
    {
        public DrowsyHandler(EffectInstance instance) : base(instance)
        {

        }

        public void OnDamage(DamageSource source)
        {
            instance.duration = instance.duration - source.amount;
        }
    }
}
