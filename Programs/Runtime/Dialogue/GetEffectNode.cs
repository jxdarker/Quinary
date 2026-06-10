using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class GetEffectNode : DialogueNode, IManualNode
{
    public Effect Effect;
    public int Duration;

    public override bool IsValid => Effect != null;

    public void DoManual(DialogueHandler handler)
    {
        GameManager.Instance.Player.GetComponent<EffectableEntity>().AddEffect(Effect, Duration);
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}