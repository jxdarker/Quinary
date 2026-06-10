using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct RandomDamage : IProvider<DamageSource>
{
    public RangeInt DamageRange;
    public DamageType Type;
    public DamageSource Get()
    {
        return new DamageSource(Type, Random.Range(DamageRange.start, DamageRange.end));
    }
}
