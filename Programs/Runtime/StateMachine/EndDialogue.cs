using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class EndDialogue : FsmStateAction
    {
        public override void OnEnter()
        {
            //DialogueManager.Instance.ForceEndDialog();
            Finish();
        }
    }
}