using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CheckPositionDistanceCondition", story: "distance between [Position] and [Target] [Operator] [Threshold]", category: "Conditions", id: "838d7c8901781bbc390dcb4fffece618")]
public partial class CheckPositionDistanceCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<float> Threshold;

    public override bool IsTrue()
    {
        if (Position.Value == null || Target.Value == null)
        {
            return false;
        }

        float distance = Vector3.Distance(Position.Value, Target.Value.position);
        return ConditionUtils.Evaluate(distance, Operator, Threshold.Value);
    }
}
