using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Target Has Effect", story: "[Target] [Operator] [effect]", category: "Conditions", id: "2c7fb0d0ba0960287415377eab285225")]
public partial class TargetHasEffectCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<HasOrHasNot> Operator;
    [SerializeReference] public BlackboardVariable<Effect> effect;

    public override bool IsTrue()
    {
        return Operator.Value.XNOR(Target.Value.GetComponent<EffectableEntity>().HasEffect(effect));
    }
}
