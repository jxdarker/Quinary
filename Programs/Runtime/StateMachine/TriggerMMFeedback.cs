using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class TriggerMMFeedback : FsmStateAction
    {
        public FsmGameObject Feedback;
        public override void Reset()
        {
            Feedback = null;
        }

        public override void OnEnter()
        {
            GameObject.Instantiate(Feedback.Value);
            Finish();
        }
    }
}