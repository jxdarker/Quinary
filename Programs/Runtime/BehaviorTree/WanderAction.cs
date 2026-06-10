using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Pathfinding;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "Wander", category: "Action", id: "a104166d40922c326e01060a26bafa7d")]
public partial class WanderAction : AStarMoveAction
{
    [SerializeReference] public BlackboardVariable<float> minWanderDistance;
    [SerializeReference] public BlackboardVariable<float> maxWanderDistance;
    [SerializeReference] public BlackboardVariable<float> minPauseDuration;
    [SerializeReference] public BlackboardVariable<float> maxPauseDuration;
    [SerializeReference] public BlackboardVariable<float> wanderRate;

    private float pauseTime;
    private float destinationReachTime;

    protected override Status OnUpdate()
    {
        if (!HasPath() || HasArrived() || seeker.GetCurrentPath().path.Count < 2)
        {
            // The agent should pause at the destination only if the max pause duration is greater than 0
            if (maxPauseDuration.Value > 0)
            {
                if (destinationReachTime == -1)
                {
                    destinationReachTime = Time.time;
                    pauseTime = Random.Range(minPauseDuration.Value, maxPauseDuration.Value);
                }
                if (destinationReachTime + pauseTime <= Time.time)
                {
                    // Only reset the time if a destination has been set.
                    if (TrySetTarget())
                    {
                        destinationReachTime = -1;
                    }
                }
            }
            else
            {
                TrySetTarget();
            }
        }
        return Status.Running;
    }
    private bool TrySetTarget()
    {
        var direction = GameObject.transform.forward + Random.insideUnitSphere * wanderRate.Value;
        var destination = GameObject.transform.position + direction.normalized * Random.Range(minWanderDistance.Value, maxWanderDistance.Value);
        var valid = false;
        destination = SamplePosition(destination, ref valid);
        if (valid)
        {
            SetMoveAction(destination);
        }
        return valid;
    }
    protected Vector3 SamplePosition(Vector3 position, ref bool valid)
    {
        GraphNode nearestNode = AstarPath.active.GetNearest(position).node;
        if (nearestNode != null && nearestNode.Walkable)
        {
            valid = true;
            return (Vector3)nearestNode.position;
        }
        valid = false;
        return position;
    }
}

