using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait On Command", story: "On Command [Message]", category: "Events", id: "7eda6ed81d7de421c619a9acd5c4ab9d")]
public partial class WaitCommandModifier : EventModifier<CommandEnum>
{
    [SerializeReference] public BlackboardVariable<CommandEnum> Message;

    protected override void OnRegisterListener()
    {
        GameObject.GetComponent<CommandableEntity>().OnCommand += OnMessageReceived;
    }
    protected override void OnUnregisterListener()
    {
        GameObject.GetComponent<CommandableEntity>().OnCommand -= OnMessageReceived;
    }
    protected override void OnEvent(CommandEnum Message)
    {
        this.Message.Value = Message;
    }
}

