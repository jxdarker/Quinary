using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "GameObject Is Null", story: "[Object] [Operator] Null", category: "Conditions", id: "3e3acd111863e59eb899dd236bd76ffd")]
public partial class GameObjectIsNullCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Object;
    [SerializeReference] public BlackboardVariable<IsOrIsNot> Operator;

    public override bool IsTrue()
    {
        return Operator.Value.XNOR(Object.Value == null);
    }
}