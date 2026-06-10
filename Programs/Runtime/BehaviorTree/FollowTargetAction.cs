using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Follow Target", story: "Follow [Target]", category: "Action", id: "d9a882b57c0417571657355455de7c4d")]
public partial class FollowTargetAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> MoveDistance;

    private bool isMoving;
    protected override Status OnStart()
    {
        base.OnStart();
        isMoving = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        var currentPosition = GameObject.transform.position;
        var targetPosition = Target.Value.transform.position;
        float distanceToTarget = Vector3.Distance(currentPosition, targetPosition);

        // 如果距離大於指定距離，開始移動
        if (distanceToTarget >= MoveDistance.Value)
        {
            Debug.Log("far");
            SetMoveAction(targetPosition, !isMoving);
            isMoving = true;
        }
        // 如果正在移動且距離小於指定距離，停止移動
        else if (isMoving && distanceToTarget < MoveDistance.Value)
        {
            Debug.Log("near");
            Stop();
            isMoving = false;
        }

        return Status.Running;
    }
}

