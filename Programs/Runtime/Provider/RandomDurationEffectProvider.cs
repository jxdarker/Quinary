using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomDurationEffectProvider : IProvider<EffectInstance>
{
    public Effect Effect;
    public int Duration;
    public EffectInstance Get()
    {
        return new EffectInstance(Effect, Random.Range(0, Duration));
    }
}
