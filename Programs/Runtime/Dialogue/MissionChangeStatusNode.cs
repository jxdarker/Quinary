using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class MissionChangeStatusNode : DialogueNode, IManualNode
{
    public Mission Mission;
    public MissionStatus MissionStatus;

    public override bool IsValid => Mission != null;

    public void DoManual(DialogueHandler handler)
    {
        GameManager.Instance.Player.GetComponent<PlayerStatus>().Missions.Find(x => x.Mission == Mission).MissionStatus = MissionStatus;
        handler.ContinueWith(this[0].Next);
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}