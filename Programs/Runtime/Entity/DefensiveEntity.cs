using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class DefensiveEntity : HealthEntity
{
    public DefenseStats defenseStats;
    protected override void DefenseDamage(ref DamageSource source, GameObject inflictor = null)
    {
        if (source.Flags == DamageSourceFlags.None && defenseStats.Defense.ContainsKey(source.type))
        {
            var damage = Math.Max(source.amount - defenseStats.Defense[source.type], 0);
            source.amount = damage;
        }
    }
    protected override void TransformDamage(ref DamageSource source, GameObject inflictor = null)
    {
        if (!source.Flags.HasFlag(DamageSourceFlags.Transformed) && defenseStats.Transform.ContainsKey(source.type))
        {
            var max = defenseStats.Transform[source.type].max;
            int transformed;
            if (source.amount > max)
            {
                transformed = max;
                source.amount = source.amount - max;
            }
            else
            {
                transformed = source.amount;
                source.amount = 0;
            }
            source.Flags = source.Flags | DamageSourceFlags.Transformed;
            Damage(new DamageSource(defenseStats.Transform[source.type].to, transformed, source.Flags), inflictor);
        }
    }
    protected override bool IsDodged(ref DamageSource source, GameObject inflictor = null)
    {
        if (!source.Flags.HasFlag(DamageSourceFlags.Inevitable) && defenseStats.Evasion.ContainsKey(source.type))
        {
            if(defenseStats.Evasion[source.type] == 1) return true;
            else if (defenseStats.Evasion[source.type] > Random.Range(0f, 1f)) return true;
        }

        return false;
    }
}
