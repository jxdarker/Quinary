using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    public class TrueLove : Effect
    {
        public GameObject ExplosionEffect;
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            Instantiate(ExplosionEffect, gameObject.transform.position,Quaternion.identity);
        }
    }
}
