using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using MoreMountains.Tools;
using System.Collections.Generic;
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Random Teleport", story: "Random Teleport In [minRadius] to [maxRadius]", category: "Action", id: "425b39bbf290ba63eb0e15ad7b8d89dd")]
public partial class RandomTeleportAction : Action
{
    [SerializeReference] public BlackboardVariable<float> minRadius;
    [SerializeReference] public BlackboardVariable<float> maxRadius;
    protected override Status OnUpdate()
    {
        Vector2 pos;
        int attempts = 0;
        const int maxAttempts = 50;

        do
        {
            pos = MMMaths.RandomVector2(new Vector2(minRadius, minRadius), new Vector2(maxRadius, maxRadius));

            attempts++;
            if (attempts >= maxAttempts)
            {
                return Status.Failure;
            }

        }
        while (!MoveEntity.CheckCollision(GameObject.transform.position + pos.ZeroZ(), 1, PhysicsUtilities.DefaultAndWall, new List<Collider2D>()));

        GameObject.transform.position += pos.ZeroZ();

        return Status.Success;
    }

}

