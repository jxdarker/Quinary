using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class SetPlayerChamber : FsmStateAction
    {
        public FsmBool SetInChamber;
        public override void Reset()
        {
            SetInChamber.Value = false;
        }

        public override void OnEnter()
        {
            if (SetInChamber.Value)
            {
                GameManager.Instance.Player.GetComponent<PlayerActionEntity>().EnterChamber();
            }
            else
            {
                GameManager.Instance.Player.GetComponent<PlayerActionEntity>().LeaveChamber();
            }
            Finish();
        }
    }
}