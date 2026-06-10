using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Discharge", story: "Discharge [Target] With [InventoryPosition]", category: "Action", id: "7ade297ebd68a2d9000df068ade193c4")]
public partial class DischargeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Vector2Int> InventoryPosition;
    [SerializeReference] public BlackboardVariable<bool> IsShootable;

    protected override Status OnStart()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[InventoryPosition];
        if (IsShootable.Value) ShootHandler.Get(GameObject).Initialize(item, GameObject, Target);
        var dischargable = item.definition as IDischargable;
        dischargable.DischargeStart(item, GameObject);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Running;
    }

    protected override void OnEnd()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[InventoryPosition];
        var dischargable = item.definition as IDischargable;
        dischargable.DischargeEnd(item, GameObject);
    }
}

