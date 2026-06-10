using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsItemCooldownReady", story: "[ItemPosition] Cooldown [Operator] Ready", category: "Conditions", id: "3f406c972feed54fd9130082e21c338b")]
public partial class IsItemCooldownReadyCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Vector2Int> ItemPosition;
    [SerializeReference] public BlackboardVariable<IsOrIsNot> Operator;

    public override bool IsTrue()
    {
        var item = GameObject.GetComponent<ItemStorageEntity>().Storage[ItemPosition];
        return Operator.Value.XNOR(!item.isOnCooldown());
    }
}
