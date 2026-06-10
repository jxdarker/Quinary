using UnityEngine;
using UnityEngine.Localization.Components;

namespace HutongGames.PlayMaker.Actions
{
    public class SetLocalizationReference : FsmStateAction
    {
        public LocalizeStringEvent LocalizeStringEvent;
        public FsmString StringTable;
        public FsmString StringEntry;

        public override void OnEnter()
        {
            LocalizeStringEvent.SetTable(StringTable.Value);
            LocalizeStringEvent.SetEntry(StringEntry.Value);
            Finish();
        }
    }
}