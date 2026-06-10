using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class RemoveAllFaultNode : DialogueNode, IManualNode
{
    public override bool IsValid => true;

    public void DoManual(DialogueHandler handler)
    {
        GameManager.Instance.Player.GetComponent<PlayerCellularCompiler>().RemoveAllFault();
        handler.ContinueWith(this[0].Next);
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}
