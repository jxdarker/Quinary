using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Chance Condition", story: "[Chance] Chance", category: "Conditions", id: "53282bf81955d3ff42963a160bd3501d")]
public partial class ChanceCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Chance;
    public override bool IsTrue()
    {
        return Chance.Value > UnityEngine.Random.Range(0f, 1f);
    }

}
