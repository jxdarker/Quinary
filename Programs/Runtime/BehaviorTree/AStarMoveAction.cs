using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Pathfinding;
using Random = UnityEngine.Random;

public abstract partial class AStarMoveAction : Action
{
    protected Seeker seeker;
    protected AIMoveEntity agent;

    protected override Status OnStart()
    {
        seeker = GameObject.GetComponent<Seeker>();
        agent = GameObject.GetComponent<AIMoveEntity>();
        return Status.Running;
    }

    protected bool HasArrived()
    {
        return agent.IsArrived;
    }
    protected bool HasPath()
    {
        return agent.path != null;
    }
    protected Vector3 Velocity()
    {
        return agent.GetSpeed() * agent.MovingDirection;
    }
    protected bool SetMoveAction((Vector3 pos, float Rotation) tuple, bool updateInstantly = false)
    {
        agent.SetMoveAction(tuple.pos, AIMoveEntity.FacingModeEnum.Custom, tuple.Rotation);
        if (updateInstantly)
        {
            agent.Destination = tuple.pos;
            agent.SetPath();
        }
        return true;
    }
    protected bool SetMoveAction(float Rotation)
    {
        agent.SetRotationOnly(Rotation);
        return true;
    }
    protected bool SetMoveAction(Vector3 target, float Rotation, bool updateInstantly = false)
    {
        agent.SetMoveAction(target, AIMoveEntity.FacingModeEnum.Custom, Rotation);
        if (updateInstantly)
        {
            agent.Destination = target;
            agent.SetPath();
        }
        return true;
    }
    protected bool SetMoveAction(Vector3 target, bool updateInstantly = false)
    {
        agent.SetMoveAction(target, AIMoveEntity.FacingModeEnum.SameAsVelocity, 0);
        if (updateInstantly)
        {
            agent.Destination = target;
            agent.SetPath();
        }
        return true;
    }
    protected void Stop()
    {
        agent.Stop();
    }
}

