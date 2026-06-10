using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : AbstractGun
{
    public GameObject Projectile;
    public GameObject ShootFeedback;
    public int DelayBeforeShoot;
    public float ProjectileSpeed;
    public float TimeBetweenShoot;
    public override float GetDelayBeforeShoot(ItemStack stack) => DelayBeforeShoot;
    public override float GetProjectileSpeed(ItemStack stack) => ProjectileSpeed;
    public override float GetTimeBetweenShoot(ItemStack stack, GameObject player) => TimeBetweenShoot;
    protected override void PlayShootFeedback(ItemStack stack, GameObject actor)
    {
        if(ShootFeedback) Instantiate(ShootFeedback, actor.transform.position, Quaternion.identity);
    }
    public override GameObject GetProjectile(ItemStack stack) => Projectile;
}
