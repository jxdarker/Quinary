using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait On Trap Triggered", story: "On Target Trigger The Trap At [Position]", category: "Events", id: "b87a6f2039e0f5073188a6667cd03741")]
public partial class WaitTrapModifier : Modifier
{
    [SerializeReference] public BlackboardVariable<Vector3> Position;

    [CreateProperty]
    private bool m_BranchRunning = false;

    protected override Status OnStart()
    {
        //GameObject.GetComponent<MoveEntity>().OnStandOnTrap += OnMessageReceived;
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
        //GameObject.GetComponent<MoveEntity>().OnStandOnTrap -= OnMessageReceived;
    }

    public void OnMessageReceived(Vector3 Message)
    {
        this.Position.Value = Message;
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

