using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitWithResetSignal", story: "Wait [Second] Seconds With Reset Signal [ResetSignal]", category: "Action", id: "5a7a3035d7e5486cd4a30651e39f49f3")]
public partial class WaitWithResetSignalAction : Action
{
    [SerializeReference] public BlackboardVariable<float> Second;
    [SerializeReference] public BlackboardVariable<bool> ResetSignal;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

