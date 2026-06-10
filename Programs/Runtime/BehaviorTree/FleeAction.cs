using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Flee", story: "Flee From [Position]", category: "Action", id: "1012997f5a77921acfc5eb9f511d6acd")]
public partial class FleeAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<Vector2> Position;
    [SerializeReference] public BlackboardVariable<float> fleedDistance = new(20);
    [SerializeReference] public BlackboardVariable<float> lookAheadDistance = new(5);

    protected override Status OnUpdate()
    {
        if (Vector3.Magnitude(GameObject.transform.position - Position.Value.ZeroZ()) > fleedDistance.Value)
        {
            return Status.Success;
        }

        SetMoveAction(Target());
        return Status.Running;
    }

    private Vector3 Target()
    {
        return GameObject.transform.position + (GameObject.transform.position - Position.Value.ZeroZ()).normalized * lookAheadDistance.Value;
    }
}

