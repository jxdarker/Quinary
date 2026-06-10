using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Detonate", story: "Detonate [Object]", category: "Action", id: "eba8a7af61398d0d01a3bfa3143a6b4d")]
public partial class DetonateAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;

    protected override Status OnStart()
    {
        Object.Value.GetComponent<BombEntity>().Detonate();
        return Status.Running;
    }
}

