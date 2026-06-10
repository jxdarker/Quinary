using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackTrait : Trait, IOnAttack
{
    public IProvider<EffectInstance> OnHitEffect;
    public IProvider<DamageSource> OnHitDamage;
    public void OnAttack(GameObject assaulter, GameObject victim)
    {
        //OnHitEffect.
    }
}
