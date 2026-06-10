using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Effects
{
    //Å¥¤£¨£
    public class Deaf : Effect
    {
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            var player = gameObject.GetComponent<PlayerSense>();
            if (player)
            {
                GameManager.Instance.GetComponent<MMSoundManager>().MuteSfx();
            }
        }
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            var player = gameObject.GetComponent<PlayerSense>();
            if (player)
            {
                GameManager.Instance.GetComponent<MMSoundManager>().UnmuteSfx();
            }
        }
    }
}