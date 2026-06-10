using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class AbstractSwingable : ItemDefinition, ISwingable, IQuickSlotUsable
{
    public virtual void UseTick(Hand hand ,ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand)
        {
            player.GetComponent<ActionEntity>().TryStartAction(Swing(stack, player), MoveStatusEnum.None);
        }
    }
    public virtual IEnumerator Swing(ItemStack stack, GameObject actor)
    {
        var speed = GetSwingSpeed(stack) * (actor.GetComponent<EffectableEntity>().HasEffect("Focused") ? 1.4f : 1f);
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        actor.GetComponent<Animator>().SetFloat("SwingSpeed", speed * 1.4f);
        actor.GetComponent<Animator>().SetTrigger("Swing");
        MeleeHandler.Get(actor).Swing(SwingFeedback(stack, actor), GetSwingSector(stack), speed, actor, stack, OnHit);

        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Swing"));
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
        actor.GetComponent<Animator>().speed = 1;
    }

    public abstract void OnHit(ItemStack stack, GameObject hitter, Collider2D hitted);
    public abstract GameObject SwingFeedback(ItemStack stack, GameObject actor);
    public virtual float GetSwingSpeed(ItemStack stack)
    {
        return 2f;
    }
    public virtual Sector GetSwingSector(ItemStack stack)
    {
        return new Sector(1, 1);
    }
}
