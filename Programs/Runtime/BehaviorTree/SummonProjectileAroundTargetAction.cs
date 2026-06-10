using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Summon Projectile Around Target", story: "summon [Projectile] around [Target]", category: "Action", id: "01f446c0670d842359e9f8ca38af4e6d")]
public partial class SummonProjectileAroundTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Projectile;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> CostTime = new(1);
    [SerializeReference] public BlackboardVariable<float> SummonRadius = new(10);
    [SerializeReference] public BlackboardVariable<float> ProjectileSpeed = new(4);

    private float starttime = 0;
    protected override Status OnStart()
    {
        starttime = Time.time;
        return Status.Running;
    }
    protected override Status OnUpdate()
    {
        if (Time.time - starttime > CostTime)
        {
            var summonpos = GameObject.transform.position + Random.Range(0f, 360f).RotZToDir().ZeroZ() * SummonRadius;
            var projectile = GameObject.Instantiate<GameObject>(Projectile, summonpos, Quaternion.identity);
            projectile.GetComponent<Rigidbody2D>().linearVelocity = (Target.Value.transform.position - summonpos).normalized * ProjectileSpeed;
            return Status.Success;
        }
        else
        {
            return Status.Running;
        }
    }
}

