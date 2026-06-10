using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitOnPercieved", story: "Wait On Percieved [Target]", category: "Events", id: "ed1e34dfcb631a192849aba9a87540dc")]
public partial class WaitPercievedModifier : EventModifier<GameObject>
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    protected override void OnRegisterListener()
    {
        GameObject.GetComponent<EntitySense>().OnPercieved += OnMessageReceived;
    }
    protected override void OnUnregisterListener()
    {
        GameObject.GetComponent<EntitySense>().OnPercieved -= OnMessageReceived;
    }
    protected override void OnEvent(GameObject Message)
    {
        Target.Value = Message;
    }
}

