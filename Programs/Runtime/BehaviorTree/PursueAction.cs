using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pursue", story: "Pursue [Target]", category: "Action", id: "d485f11b7257eb2bc321344825454556")]
public partial class PursueAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<float> targetDistPrediction;
    [SerializeReference] public BlackboardVariable<float> targetDistPredictionMult;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> successDistance;

    private Vector3 targetPosition;
    protected override Status OnStart()
    {
        Debug.Log("pursuenew");
        base.OnStart();
        targetPosition = Target.Value.transform.position;
        SetMoveAction(GetTarget() ,true);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        SetMoveAction(GetTarget());

        if (Vector3.Distance(GameObject.transform.position, Target.Value.transform.position) < successDistance)
        {
            return Status.Success;
        }

        return Status.Running;
    }
    private (Vector3 pos, float Rotation) GetTarget()
    {
        // Calculate the current distance to the target and the current speed
        Vector2 delta = Target.Value.transform.position - GameObject.transform.position;
        var distance = delta.magnitude;
        var speed = Velocity().magnitude;

        float futurePrediction = 0;
        // Set the future prediction to max prediction if the speed is too small to give an accurate prediction
        if (speed <= distance / targetDistPrediction)
        {
            futurePrediction = targetDistPrediction;
        }
        else
        {
            futurePrediction = (distance / speed) * targetDistPredictionMult; // the prediction should be accurate enough
        }

        // Predict the future by taking the velocity of the target and multiply it by the future prediction
        var prevTargetPosition = targetPosition;
        targetPosition = Target.Value.transform.position;
        return (targetPosition + (targetPosition - prevTargetPosition) * futurePrediction, delta.DirToRotZ());
    }
}

