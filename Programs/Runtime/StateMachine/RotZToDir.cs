using HutongGames.PlayMaker;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class RotZToDir : FsmStateAction
    {
        public FsmFloat RotZ;
        public FsmVector2 Dir;
        public override void Reset()
        {
            RotZ.Value = 0;
            Dir.Value = Vector2.zero;
        }

        public override void OnEnter()
        {
            Dir.Value = Vector2Extension.DegToVec(RotZ.Value);
            Finish();
        }
    }
}