using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class SetCharacter : FsmStateAction
    {
        public FsmObject Character;
        public override void OnEnter()
        {
            GameManager.CreateDungeonSavedFile((CharacterDefinition)Character.Value);
            Finish();
        }
    }
}