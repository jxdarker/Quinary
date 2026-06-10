using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tossable : ItemDefinition, IQuickSlotUsable, ITossable
{
    public GameObject GameObjectThrowOut;
    public GameObject ThrowFeedback;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand)
        {
            var ClickPos = player.GetComponent<PlayerInputEntity>().MouseWorldPos;
            player.GetComponent<ActionEntity>().TryStartAction(Toss(stack, ClickPos - (Vector2)player.transform.position, player));
            ItemStack.Cost(ref player.GetComponent<PlayerInventory>().MainHoldingItem, 1);
        }
    }
    /*
     * projectile¨üstackªº­×§ï
     */
    public virtual void InitializeProjectile(GameObject projectile, ItemStack stack, GameObject player)
    {

    }

    public virtual IEnumerator Toss(ItemStack stack, Vector2 destination, GameObject shooter)
    {
        if (!ActionEntity.CanDoAction(shooter)) yield break;

        ShootHandler.Get(shooter).Toss(destination, GameObjectThrowOut, shooter, (x) => InitializeProjectile(x, stack, shooter));
        shooter.GetComponent<Animator>().SetTrigger("Throw");
        Instantiate(ThrowFeedback, shooter.transform.position, Quaternion.identity);

        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
    }
    public virtual IEnumerator LinearToss(ItemStack stack, Vector2 center, GameObject shooter, float distance, int amount)
    {
        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        ShootHandler.Get(shooter).LinearToss(amount, center, distance, GameObjectThrowOut, shooter, (x) => InitializeProjectile(x, stack, shooter));
        shooter.GetComponent<Animator>().SetTrigger("Throw");
        Instantiate(ThrowFeedback, shooter.transform.position, Quaternion.identity);

        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
    }
    public virtual IEnumerator CircularToss(ItemStack stack, Vector2 center, GameObject shooter, float totalAngle, int amount)
    {
        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        ShootHandler.Get(shooter).CircularToss(amount, center, totalAngle, GameObjectThrowOut, shooter, (x) => InitializeProjectile(x, stack, shooter));
        shooter.GetComponent<Animator>().SetTrigger("Throw");
        Instantiate(ThrowFeedback, shooter.transform.position, Quaternion.identity);

        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
    }
}
