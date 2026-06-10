using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SearchProjectileIsOwner", story: "Search [Projectile] [Operator] [Owner] In [Range]", category: "Action", id: "10728f5a8914998c7a15269736d3a081")]
public partial class SearchProjectileIsOwnerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Projectile;
    [SerializeReference] public BlackboardVariable<IsOrIsNot> Operator;
    [SerializeReference] public BlackboardVariable<GameObject> Owner;
    [SerializeReference] public BlackboardVariable<float> Range;

    private List<Collider2D> _colliders = new();
    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Projectile.Value = null;
        Physics2D.OverlapCircle(GameObject.transform.position, Range, PhysicsUtilities.Projectile, _colliders);
        foreach (Collider2D collider in _colliders)
        {
            var bullet = collider.GetComponent<BulletEntity>();
            if (bullet)
            {
                if (Operator.Value.XNOR(bullet.Assaulter == Owner.Value))
                {
                    Projectile.Value = collider.gameObject;
                }
            }
        }
        return Status.Success;
    }
}

