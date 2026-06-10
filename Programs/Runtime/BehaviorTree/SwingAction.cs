using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Swing", story: "Swing [ItemPosition]", category: "Action", id: "721e8493a9e003d6d0195b5007673f79")]
public partial class SwingAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2Int> ItemPosition;

    protected override Status OnUpdate()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        var actionentity = GameObject.GetComponent<ActionEntity>();
        var swingable = item.definition as ISwingable;
        if (!actionentity.IsInProgress) actionentity.TryStartAction(swingable.Swing(item, GameObject), MoveStatusEnum.None);
        return Status.Running;
    }
}

