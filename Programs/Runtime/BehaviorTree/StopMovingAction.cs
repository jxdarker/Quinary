using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Stop Moving", story: "Stop Moving", category: "Action", id: "72c8314515e4823daa81e7e4681c69ad")]
public partial class StopMovingAction : AStarMoveAction
{
    protected override Status OnStart()
    {
        base.OnStart();
        Stop();
        return Status.Success;
    }

}

