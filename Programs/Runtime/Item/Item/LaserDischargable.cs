using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDischargable : Dischargable, ILaserItem
{
    public float LaserWidth;
    public int Damage;
    public float DamageTime;
    public DamageSource Source;

    public float GetLaserWidth(ItemStack stack) => LaserWidth;
    public int GetDamage(ItemStack stack, GameObject player) => Damage;
    public float GetDamageTime(ItemStack stack) => DamageTime;
    public override void DischargeStart(ItemStack stack, GameObject player)
    {
        DischargeHandler.Get(player).StartDischarge(stack, player, DischargeFeedback);
        DischargeHandler.Get(player).Feedback.GetComponent<LaserFeedback>().Initialize(stack, player);
    }
    public virtual void OnDamageTick(ItemStack stack, GameObject player, GameObject victim)
    {
        var effectable = player.GetComponent<EffectableEntity>();
        victim.GetComponent<HealthEntity>().Damage(Source, player);
    }
}
