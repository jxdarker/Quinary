using CharlieMadeAThing.NeatoTags.Core;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Can See Target", story: "Can See [Target] With [Tag]", category: "Conditions", id: "d0653ccf7a48db7b652e0625c5a58707")]
public partial class CanSeeTargetCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<NeatoTag> Tag;
    private float FieldOfViewAngle;
    private float ViewDistance;

    private List<Collider2D> _colliders = new();
    public override void OnStart()
    {
        var sense = GameObject.GetComponent<AbstractEntitySense>();
        FieldOfViewAngle = sense.GetVisionAngle();
        ViewDistance = sense.GetVisionRadius();
    }
    public override bool IsTrue()
    {
        Target.Value = null;

        Physics2D.OverlapCircle(GameObject.transform.position, ViewDistance, PhysicsUtilities.Default, _colliders);
        foreach (Collider2D collider in _colliders)
        {
            GameObject potentialTarget = collider.gameObject;

            if (potentialTarget == GameObject) continue;

            Vector2 directionToTarget = GameObject.transform.position - potentialTarget.transform.position;

            Debug.Log(collider, collider);
            if (!collider.gameObject.HasTag(Tag)) continue;
            if (Mathf.Abs(GameObject.transform.rotation.QuatToRotZ() - directionToTarget.DirToRotZ()) > FieldOfViewAngle * 0.5f) continue;

            RaycastHit2D hit = Physics2D.Raycast(GameObject.transform.position, directionToTarget, ViewDistance, LayerMask.GetMask("Entity", "Wall"));

            if (hit.transform && hit.transform.gameObject.layer != LayerMask.NameToLayer("Wall"))
            {
                Target.Value = potentialTarget;
                return true;
            }

        }

        return false;
    }
}
