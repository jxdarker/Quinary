using UnityEngine;

namespace Effects
{
    public class Blind : Effect
    {
        public GameObject BlindEffect; //幫玩家上這個效果 因為如果不是玩家的話 就不用顯示致盲效果 把他的視野改為0就好
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            var player = gameObject.GetComponent<PlayerSense>();
            if (player)
            {
                instance.DuringEffectFeedback = Instantiate(BlindEffect, gameObject.transform.position, Quaternion.identity, gameObject.transform);
            }
        }
    }
}