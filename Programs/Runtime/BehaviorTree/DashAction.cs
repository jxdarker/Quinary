using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Dash", story: "Dash With [ItemPosition]", category: "Action", id: "ee40a2882e1591fc219ed596eaec9470")]
public partial class DashAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2Int> ItemPosition;

    protected override Status OnUpdate()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        var actionentity = GameObject.GetComponent<ActionEntity>();
        var dashable = item.definition as IDashable;
        if (!actionentity.IsInProgress) GameObject.GetComponent<ActionEntity>().TryStartAction(dashable.Dash(item, GameObject), MoveStatusEnum.Run);
        return Status.Running;
    }
}

