using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ViewAround", story: "View Around", category: "Action", id: "5e4cae948d5fde31b2c6afbc139511ac")]
public partial class ViewAroundAction : Action
{
    [SerializeReference] public BlackboardVariable<float> RotateSpeed;
    private float _rotateAccumulator;
    protected override Status OnStart()
    {
        _rotateAccumulator = 0;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // 累加旋轉角度
        _rotateAccumulator += RotateSpeed.Value * Time.fixedDeltaTime;

        // 如果已經轉滿 360 度，完成動作
        if (_rotateAccumulator >= 360f)
        {
            return Status.Success;
        }

        // 還在旋轉中，繼續執行
        GameObject.transform.Rotate(Vector3.forward, RotateSpeed.Value * Time.fixedDeltaTime);
        return Status.Running;
    }
}

