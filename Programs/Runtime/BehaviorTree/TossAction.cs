using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Toss", story: "Toss [ItemPosition] To [Target]", category: "Action", id: "26290fb2f736ae403691ea7f3021b5f8")]
public partial class TossAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2Int> ItemPosition;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    protected override Status OnUpdate()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        var actionentity = GameObject.GetComponent<ActionEntity>();
        var tossable = item.definition as ITossable;
        if (!actionentity.IsInProgress) actionentity.TryStartAction(tossable.Toss(item, Target.Value.transform.position, GameObject), MoveStatusEnum.None);
        return Status.Running;
    }
}

