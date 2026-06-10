using UnityEngine;
using UnityEngine.Tilemaps;

public class BibulousTrait : Trait, IOnEffect
{
    public StatsModifier modifier = new() { flatWeight = 2 };
    public void OnEffectStart(EffectableEntity entity, EffectInstance instance)
    {
        if (instance.effect == Effect.GetEffect("Soaked"))
        {
            entity.GetComponent<PlayerStatus>().AddModifier(modifier, this);
        }
    }
    public void OnEffectEnd(EffectableEntity entity, EffectInstance instance)
    {
        if (instance.effect == Effect.GetEffect("Soaked"))
        {
            entity.GetComponent<PlayerStatus>().RemoveModifier(this);
        }
    }
}
