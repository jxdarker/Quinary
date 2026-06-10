using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Bullet Is In Range", story: "If [Projectile] not with [Owner] [Operator] in [Range]", category: "Conditions", id: "000c97ac1996f614023f21c498e89a84")]
public partial class BulletIsInRangeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Projectile;
    [SerializeReference] public BlackboardVariable<GameObject> Owner;
    [SerializeReference] public BlackboardVariable<IsOrIsNot> Operator;
    [SerializeReference] public BlackboardVariable<float> Range;

    private List<Collider2D> _colliders = new();
    public override bool IsTrue()
    {
        Physics2D.OverlapCircle(GameObject.transform.position, Range, PhysicsUtilities.Projectile, _colliders);
        foreach (Collider2D collider in _colliders)
        {
            var bullet = collider.GetComponent<BulletEntity>();
            if (bullet)
            {
                if (bullet.Assaulter != Owner.Value)
                {
                    Projectile.Value = collider.gameObject;
                    return Operator.Value.XNOR(true);
                }
            }
        }
        if (Projectile != null) Projectile.Value = null;
        return Operator.Value.XNOR(false);
    }
}
