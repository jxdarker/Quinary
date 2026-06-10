using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class MoneyNode : DialogueNode, IManualNode
{
    public int MoneyChange;

    public override bool IsValid => MoneyChange != 0;

    public void DoManual(DialogueHandler handler)
    {
        GameManager.Instance.Player.GetComponent<PlayerStatus>().Money += MoneyChange;
        handler.ContinueWith(this[0].Next);
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}