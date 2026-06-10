using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaberMorph : HandMorph, ISwingable
{
    public int Damage;
    public Sector Sector;
    public int SwingTime;
    public GameObject SlashFeedback;
    public override void UseTick(Hand hand, ItemStack stack, GameObject player)
    {
        player.GetComponent<ActionEntity>().TryStartAction(Swing(stack, player), MoveStatusEnum.None);
    }
    public IEnumerator Swing(ItemStack stack, GameObject actor)
    {
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        MeleeHandler.Get(actor).Swing(SlashFeedback, Sector, SwingTime, actor, stack, OnHit);
        actor.GetComponent<Animator>().SetTrigger("Swing");

        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Swing"));
        yield return new WaitUntil(() => actor.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
    }
    public void OnHit(ItemStack stack, GameObject hitter, Collider2D hitted)
    {
        if (hitted.GetComponent<HealthEntity>() != null)
        {
            hitted.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Sharp, Damage));
        }
    }
}
