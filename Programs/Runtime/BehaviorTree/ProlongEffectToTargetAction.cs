using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Prolong Effect To Target", story: "Prolong [Effect] On [Target]", category: "Action", id: "23e2a3be06ef43fcd1a826f3b658746e")]
public partial class ProlongEffectToTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Effect> Effect;
    [SerializeReference] public BlackboardVariable<float> Time;

    protected override Status OnStart()
    {
        Target.Value.GetComponent<EffectableEntity>().ProlongEffect(Effect, Time);
        return Status.Success;
    }
}

