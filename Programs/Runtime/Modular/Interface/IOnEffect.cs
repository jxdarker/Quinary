using UnityEngine;

public interface IOnEffect
{
    public void OnEffectStart(EffectableEntity entity, EffectInstance instance);
    public void OnEffectEnd(EffectableEntity entity, EffectInstance instance);
}
