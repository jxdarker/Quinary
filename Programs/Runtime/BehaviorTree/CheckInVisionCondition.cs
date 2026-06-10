using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckInVision", story: "[Target] is in [Player] Vision of Radius [Radius] Angle [Angle]", category: "Conditions", id: "b8ead4ff3b33b84c10635fd00ebccc7f")]
public partial class CheckInVisionCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> Radius;
    [SerializeReference] public BlackboardVariable<float> Angle;

    public override bool IsTrue()
    {
        if (Player.Value == null || Target.Value == null) return false;
        Vector3 playerPos = Player.Value.transform.position;
        Vector3 targetPos = Target.Value.transform.position;

        float distance = Vector3.Distance(playerPos, targetPos);
        if (distance > Radius.Value) return false;

        Vector3 dirToTarget = (targetPos - playerPos).normalized;
        float angleToTarget = Vector3.Angle(Player.Value.transform.forward, dirToTarget);
        if (angleToTarget > Angle.Value * 0.5f) return false;

        return true;
    }
}
