using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using CharlieMadeAThing.NeatoTags.Core;
using System.Collections.Generic;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Search Target With Tag In Vision", story: "Search [Target] With [Tag] in Vision", category: "Action", id: "ff1be83aee35a5106e1ff799d0503c4c")]
public partial class SetTargetInVisionAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<NeatoTag> Tag;

    private List<Collider2D> _colliders = new();
    private AbstractEntitySense sense;
    protected override Status OnStart()
    {
        sense = GameObject.GetComponent<AbstractEntitySense>();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Target.Value = null;
        
        var FieldOfViewAngle = sense.GetVisionAngle();
        var ViewDistance = sense.GetVisionRadius();

        Physics2D.OverlapCircle(GameObject.transform.position, ViewDistance, PhysicsUtilities.Entity, _colliders);
        foreach (Collider2D collider in _colliders)
        {
            GameObject potentialTarget = collider.gameObject;

            if (potentialTarget == GameObject) continue;//不能自己

            Vector2 directionToTarget = potentialTarget.transform.position - GameObject.transform.position;

            if (!collider.gameObject.HasTag(Tag)) continue;
            if (Mathf.DeltaAngle(GameObject.transform.rotation.QuatToRotZ(), directionToTarget.DirToRotZ()) > FieldOfViewAngle * 0.5f) continue;

            RaycastHit2D hit = Physics2D.Raycast(GameObject.transform.position, directionToTarget, ViewDistance, LayerMask.GetMask("Wall"));

            if (!hit.collider || hit.distance > directionToTarget.magnitude) //設entity會打到自己 不設會穿玩家打牆
            {
                Target.Value = potentialTarget;
            }
        }
        return Status.Running;
    }
}

