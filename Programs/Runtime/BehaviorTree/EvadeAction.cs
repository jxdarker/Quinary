using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Evade", story: "Evade From [Target]", category: "Action", id: "f577ab89fa177a73fa5c55fcbf9bf70d")]
public partial class EvadeAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<float> evadeDistance = new(20);
    [SerializeReference] public BlackboardVariable<float> lookAheadDistance = new(5);
    [SerializeReference] public BlackboardVariable<float> targetDistPrediction = new(10);
    [SerializeReference] public BlackboardVariable<float> targetDistPredictionMult = new(10);
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<int> maxInterations = new(1);

    private Vector3 targetPosition;
    protected override Status OnStart()
    {
        base.OnStart();

        targetPosition = Target.Value.transform.position;
        if (maxInterations == 0)
        {
            Debug.LogWarning("Error: Max iterations must be greater than 0");
            maxInterations.Value = 1;
        }
        SetMoveAction(GetTarget(0), true);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Vector3.Magnitude(GameObject.transform.position - Target.Value.transform.position) > evadeDistance.Value)
        {
            return Status.Success;
        }

        var interation = 0;
        while (!SetMoveAction(GetTarget(interation)) && interation < maxInterations - 1)
        {
            interation++;
        }
        return Status.Running;
    }
    private (Vector3 pos, float Rotation) GetTarget(int iteration)
    {
        Vector2 delta = Target.Value.transform.position - GameObject.transform.position;
        var distance = delta.magnitude;
        var speed = Velocity().magnitude;

        float futurePrediction = 0;
        if (speed <= distance / targetDistPrediction.Value)
        {
            futurePrediction = targetDistPrediction.Value;
        }
        else
        {
            futurePrediction = (distance / speed) * targetDistPredictionMult.Value; // the prediction should be accurate enough
        }

        // Predict the future by taking the velocity of the target and multiply it by the future prediction
        var prevTargetPosition = targetPosition;
        targetPosition = Target.Value.transform.position;
        var position = targetPosition + (targetPosition - prevTargetPosition) * futurePrediction;

        return (GameObject.transform.position + (GameObject.transform.position - position).normalized * lookAheadDistance.Value * ((maxInterations - iteration) / maxInterations), delta.DirToRotZ());
    }
}

