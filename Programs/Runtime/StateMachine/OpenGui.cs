using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class OpenGui : FsmStateAction
    {
        public FsmString UIName;
        public override void OnEnter()
        {
            if (GameManager.Instance.OpeningGui == null)
            {
                var player = GameManager.Instance.Player;
                GameManager.Instance.OpenGui(UIName.Value, player, Fsm.GameObject);
            }
            Finish();
        }
    }
}