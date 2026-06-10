using System.Collections.Generic;
using UnityEngine;

namespace Effects
{
    //瞄準晃動、人物晃動
    public class Dizzy : StatusModifyEffect
    {
        public GameObject DizzyEffect;
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            if (gameObject.GetComponent<PlayerSense>())
            {
                var go = Instantiate(DizzyEffect, gameObject.transform.position, Quaternion.identity, gameObject.transform);
                instance.DuringEffectFeedback = go;
            }
        }
    }
}