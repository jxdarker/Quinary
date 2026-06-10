using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct ChanceEffectProvider : IProvider<EffectInstance>
{
    [Range(0f, 1f)]
    public float Chance;
    public EffectInstance Effect;
    public EffectInstance Get()
    {
        if (Chance > Random.Range(0f, 1f))
        {
            return Effect;
        }
        else return default;
    }
}
