using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio.DialogueSystem;
using ZetanStudio.DialogueSystem.UI;
using ZetanStudio.UI;

namespace HutongGames.PlayMaker.Actions
{
    public class InteractDialogue : FsmStateAction
    {
        public Dialogue dialogue;
        public override void OnEnter()
        {
            WindowManager.OpenWindow<DialogueWindow>(dialogue);
            Finish();
        }
    }
}