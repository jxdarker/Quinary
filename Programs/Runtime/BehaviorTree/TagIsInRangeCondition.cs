using CharlieMadeAThing.NeatoTags.Core;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Tag Is In Range", story: "If [Target] with [Tag] [Operator] in [Range]", category: "Conditions", id: "b24354951b8cb9b92ffb1c71d8f3a6b2")]
public partial class TagIsInRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<NeatoTag> Tag;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<IsOrIsNot> Operator;
    [SerializeReference] public BlackboardVariable<float> Range;

    private List<Collider2D> _colliders = new();
    public override bool IsTrue()
    {
        _colliders.Clear();
        Physics2D.OverlapCircle(GameObject.transform.position, Range, PhysicsUtilities.Entity, _colliders);
        foreach (Collider2D collider in _colliders)
        {
            if (collider.gameObject.HasTag(Tag))
            {
                Target.Value = collider.gameObject;
                return Operator.Value.XNOR(true);
            }
        }
        if (Target != null) Target.Value = null;
        return Operator.Value.XNOR(false);
    }

}
