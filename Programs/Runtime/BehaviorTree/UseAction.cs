using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Use", story: "Use [ItemPosition] With [Hand]", category: "Action", id: "f70fd3f216acbc58ee3f200890934998")]
public partial class UseAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2Int> ItemPosition;
    [SerializeReference] public BlackboardVariable<Hand> Hand;

    protected override Status OnStart()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        var usable = item.definition as IQuickSlotUsable;
        usable.UseStart(Hand, item, GameObject);
        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        return Status.Success;
    }
    protected override void OnEnd()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        var usable = item.definition as IQuickSlotUsable;
        usable.UseEnd(Hand, item, GameObject);
    }
}

