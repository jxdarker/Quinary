using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

public abstract class EventModifier<T> : Modifier
{
    [CreateProperty]
    private bool m_BranchRunning = false;

    protected abstract void OnRegisterListener();
    protected override Status OnStart()
    {
        OnRegisterListener();
        return Status.Waiting;
    }

    protected override Status OnUpdate()
    {
        if (Child != null)
        {
            EndNode(Child);
        }

        m_BranchRunning = false;
        return Status.Waiting;

    }
    protected override void OnEnd()
    {
        OnUnregisterListener();
    }
    protected abstract void OnUnregisterListener();

    protected abstract void OnEvent(T Message);
    public virtual void OnMessageReceived(T Message)
    {
        OnEvent(Message);

        if (Child == null)
        {
            AwakeNode(this);
            return;
        }

        CurrentStatus = Status.Waiting;

        if (!m_BranchRunning)
        {
            m_BranchRunning = true;
            StartNode(Child);
            return;
        }

        EndNode(Child);
        StartNode(Child);
    }
}
