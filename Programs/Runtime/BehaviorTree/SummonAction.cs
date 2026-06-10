using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Summon", story: "Summon [Prefab]", category: "Action", id: "7d48732c9be3f5debd081bc8c38894e2")]
public partial class SummonAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Prefab;
    [SerializeReference] public BlackboardVariable<float> CostTime;
    private float starttime = 0;
    protected override Status OnStart()
    {
        starttime = Time.time;
        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        if (Time.time - starttime > CostTime)
        {
            GameObject.Instantiate(Prefab, GameObject.transform.position, Quaternion.identity);
            return Status.Success;
        }
        else
        {
            return Status.Running;
        }
    }
}

