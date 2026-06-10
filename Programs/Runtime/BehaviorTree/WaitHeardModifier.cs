using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait On Heard", story: "On Heard At [Position]", category: "Events", id: "45ca6c470c86e4b03f997b2f1e9b027b")]
public partial class WaitHeardModifier : EventModifier<Vector3>
{
    [SerializeReference] public BlackboardVariable<Vector3> Position;
    protected override void OnRegisterListener()
    {
        GameObject.GetComponent<EntitySense>().OnHeard += OnMessageReceived;
    }
    protected override void OnUnregisterListener()
    {
        GameObject.GetComponent<EntitySense>().OnHeard -= OnMessageReceived;
    }
    protected override void OnEvent(Vector3 Message)
    {
        Position.Value = Message;
    }
}

