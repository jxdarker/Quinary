using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class ProlongEffect : FsmStateAction
    {
        public FsmGameObject Target;
        public FsmObject Effect;
        public FsmFloat Time;
        public bool everyFrame;
        public override void Reset()
        {
            Target = null;
            Effect = null;
            Time = 0;
            everyFrame = false;
        }

        public override void OnEnter()
        {
            Target.Value.GetComponent<EffectableEntity>().ProlongEffect((Effect)Effect.Value, Time.Value);
            if (!everyFrame)
            {
                Finish();
            }
        }
        public override void OnUpdate()
        {
            Target.Value.GetComponent<EffectableEntity>().ProlongEffect((Effect)Effect.Value, Time.Value);
        }
    }
}