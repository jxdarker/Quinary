using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class OpenInfoHologram : FsmStateAction
    {
        public FsmString Text;
        public override void OnEnter()
        {
            if (GameManager.Instance.OpeningGui == null)
            {
                var player = GameManager.Instance.Player;
                GameManager.Instance.OpenGui("InfoHologram", player, Fsm.GameObject);
                GameManager.Instance.OpeningGui.GetComponent<InfoHologramUI>().SetText(Text.Value);
            }
            Finish();
        }
    }
}