using CharlieMadeAThing.NeatoTags.Core;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Cause Detected", story: "Cause Detected [Position] To [Tag]", category: "Action", id: "43a0db435b8bf64b6957aca55552a558")]
public partial class CauseDetectedAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector2> Position;
    [SerializeReference] public BlackboardVariable<NeatoTag> Tag;

    protected override Status OnStart()
    {
        var gos = Tagger.FilterGameObjects(GameObject.FindGameObjectsWithTag("Entity")).WithTag(Tag.Value).GetMatches();
        foreach(var go in gos)
        {
            go.GetComponent<EntitySense>().CauseDetected(go.transform.position);
        }
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }
}

