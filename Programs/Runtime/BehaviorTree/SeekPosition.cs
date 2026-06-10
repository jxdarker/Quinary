using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Seek", story: "Seek [Position]", category: "Action", id: "839e399d87332ed6492f9b359fb9b611")]
public partial class SeekAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<Vector2> Position;
    protected override Status OnStart()
    {
        base.OnStart();
        SetMoveAction(Position.Value.ZeroZ(), true);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (HasArrived())
        {
            return Status.Success;
        }

        SetMoveAction(Position.Value.ZeroZ());

        return Status.Running;
    }
}

