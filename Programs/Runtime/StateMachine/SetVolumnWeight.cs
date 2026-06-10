using HutongGames.PlayMaker;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HutongGames.PlayMaker.Actions
{
    public class SetVolumnWeight : FsmStateAction
    {
        public Volume volumn;
        public FsmAnimationCurve curve;
        public FsmFloat time;
        private float timeAccumulate;
        public override void Reset()
        {
            timeAccumulate = 0;
        }

        public override void OnUpdate()
        {
            if (timeAccumulate > time.Value)
            {
                Finish();
            }
            timeAccumulate += Time.deltaTime;
            volumn.weight = curve.curve.Evaluate(timeAccumulate / time.Value);
        }

    }
}