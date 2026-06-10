using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CheckInPlayerSight", story: "Check [Target] In [Player] Vision", category: "Action", id: "61f18c2863bb18f5295043ae0d7673af")]
public partial class CheckInPlayerSightAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Radius;
    [SerializeReference] public BlackboardVariable<int> Angle;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 playerPos = Player.Value.transform.position;
        Vector3 targetPos = Target.Value.transform.position;

        float distance = Vector3.Distance(playerPos, targetPos);
        if (distance > Radius.Value)return Status.Failure;

        Vector3 dirToTarget = (targetPos - playerPos).normalized;
        float angleToTarget = Vector3.Angle(Player.Value.transform.forward, dirToTarget);
        if (angleToTarget > Angle.Value * 0.5f)
            return Status.Failure;

        return Status.Success;
    }
}

