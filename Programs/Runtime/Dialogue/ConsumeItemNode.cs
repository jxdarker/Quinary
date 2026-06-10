using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class ConsumeItemNode : DialogueNode, IManualNode
{
    public ItemDefinition Definition;
    public int Amount;

    public override bool IsValid => Definition != null;

    public void DoManual(DialogueHandler handler)
    {
        handler.ContinueWith(this[0].Next);
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}