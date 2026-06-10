using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "KeepDistance", story: "Keep [MinDistance] to [MaxDistance] Distance With [Target]", category: "Action", id: "7b88d983a4c284be382a1dcda28ad6e0")]
public partial class KeepDistanceAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> MaxDistance;
    [SerializeReference] public BlackboardVariable<float> MinDistance;

    protected override Status OnStart()
    {
        base.OnStart();

        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        var delta = GameObject.transform.position - Target.Value.transform.position;
        Vector3 direction = delta.normalized;
        var distance = delta.magnitude;
        if (distance > MaxDistance)
        {
            SetMoveAction(GetTarget(direction));
        }
        else if (distance < MinDistance)
        {
            SetMoveAction(GetInverseTarget(direction));
        }
        else
        {
            SetMoveAction((-(Vector2)direction).DirToRotZ());
        }
        return Status.Running;
    }
    private (Vector3 pos, float Rotation) GetTarget(Vector3 direction)
    {
        return (Target.Value.transform.position + direction * MaxDistance, (-(Vector2)direction).DirToRotZ());
    }
    private (Vector3 pos, float Rotation) GetInverseTarget(Vector3 direction)
    {
        return (Target.Value.transform.position + direction * MinDistance, (-(Vector2)direction).DirToRotZ());
    }
}

