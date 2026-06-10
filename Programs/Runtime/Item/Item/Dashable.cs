using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Dashable : ItemDefinition, IDashable
{
    public float ChargeTime;
    public float DashTime;
    public float RecoveryTime;
    public float DashForce;

    public bool TriggerCollisionEvent;
    public bool IsBash;
    public DamageSource DamageOnDash;
    public GameObject DashableFeedback;
    public virtual IEnumerator Dash(ItemStack stack, GameObject actor)
    {
        var animator = actor.GetComponent<Animator>();
        var animEvent = animator.GetBehaviour<ActionAnimationEvent>();
        if (animEvent != null)
        {
            animEvent.SetupDashInfo(stack, this);
        }

        yield return new WaitUntil(() => actor.GetComponent<Animator>().CanAction());
        animator.SetTrigger(IsBash ? "Bash" : "Dash");
        //yield return new WaitForSeconds(ChargeTime);

        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(IsBash ? "Bash" : "Dash"));


        float time = 0f;
        bool collision = false;
        GameObject fb = null;
        var dir = actor.ObjToDir();

        if (TriggerCollisionEvent) actor.GetComponent<CollisionEventEntity>().Collision += OnCollision;
        if (DashableFeedback) fb = Instantiate(DashableFeedback, actor.transform);


        while (time < DashTime && !collision)
        {
            actor.GetComponent<Rigidbody2D>().AddForce(DashForce * dir);
            time += Time.fixedDeltaTime;
            yield return null;
        }

        if (TriggerCollisionEvent) actor.GetComponent<CollisionEventEntity>().Collision -= OnCollision;
        if (fb) Destroy(fb);
        yield return new WaitUntil(() => actor.GetComponent<Animator>().CanAction());
        yield return new WaitForSeconds(RecoveryTime);

        void OnCollision(Collision2D c)
        {
            if (c.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                collision = true;
            }
        }
    }
    public virtual void OnDashFrame(ItemStack stack, GameObject actor)
    {
        WorldUtilities.ApplyDamageInRadius(actor.transform.position, actor.ObjToDir(), new Sector(2,360), actor, stack, DefaultOnHit);

        void DefaultOnHit(ItemStack stack, GameObject hitter, Collider2D hitted)
        {
            if (hitted.GetComponent<HealthEntity>() != null)
            {
                hitted.GetComponent<HealthEntity>().Damage(DamageOnDash);
            }
            if (hitted.GetComponent<Rigidbody2D>() != null)
            {
                hitted.GetComponent<Rigidbody2D>().AddForce(FacingUtilities.ObjToDir(hitter) * 5);
            }
        }
    }
}
