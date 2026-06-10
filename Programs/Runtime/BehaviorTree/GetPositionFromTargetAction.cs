using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Get Position From Target", story: "Get [Position] From [Target]", category: "Action", id: "dc7696ab6d9d7f99dd6cb27afb3d7741")]
public partial class GetPositionFromTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2> Position;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        Position.Value = Target.Value.transform.position;
        return Status.Success;
    }
}

