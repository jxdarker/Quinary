using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    public class Stealth : StatusModifyEffect
    {
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            gameObject.transform.Find("Preference").GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
        }
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            gameObject.transform.Find("Preference").GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
        }
    }
}