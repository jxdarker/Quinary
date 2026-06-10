using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlamethrowerMorph : DischargableMorph, IShootable
{
    public GameObject Projectile;
    public GameObject ShootFeedback;
    public float ProjectileSpeed;
    public float TimeBetweenShoot;
    public int PowerCostPerShoot;
    public override void DischargeStart(ItemStack stack, GameObject player)
    {
        if (player.GetComponent<EffectableEntity>().HasEffect("Chord"))
        {
            ShootHandler.Get(player).StartContinuousShoot();
        }
        else
        {
            DischargeHandler.Get(player).StartDischarge(stack, player, Feedback);
        }
    }
    public override void DischargeEnd(ItemStack stack, GameObject player)
    {
        if (player.GetComponent<EffectableEntity>().HasEffect("Chord"))
        {
            ShootHandler.Get(player).StopContinuousShoot();
        }
        else
        {
            DischargeHandler.Get(player).StopDischarge(stack, player);
        }
    }
    public void Shoot(ItemStack stack, GameObject shooter)
    {
        if (shooter.GetComponent<PlayerStatus>().UpdatePowerIfEnough(PowerCostPerShoot))
        {
            GameManager.Instance.SetItemStackCooldown(stack, TimeBetweenShoot);
            CreateProjectile(stack, shooter, ShootHandler.Get(shooter));
            PlayShootFeedback(stack, shooter, shooter.transform.position);
            ApplyRecoilForce(stack, shooter);
        }
    }
    protected void PlayShootFeedback(ItemStack stack, GameObject actor, Vector2 pos)
    {
        Instantiate(ShootFeedback, actor.transform.position, Quaternion.identity);
    }
    protected GameObject CreateProjectile(ItemStack stack, GameObject shooter, ShootHandler handler)
    {
        var startpos = handler.transform.position;
        var startrot = handler.transform.rotation;
        var projectile = Instantiate(Projectile, startpos, shooter.transform.rotation);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = ProjectileSpeed * startrot.QuatToDir();
        return projectile;
    }
    public void ApplyRecoilForce(ItemStack stack, GameObject shooter)
    {
        //��y�O
        var magnitude = Random.Range(-400, -300);
        shooter.GetComponent<Rigidbody2D>().AddForce(magnitude * FacingUtilities.ObjToDir(shooter));
    }
    public bool CanShoot(ItemStack stack, GameObject player)
    {
        return player.GetComponent<PlayerStatus>().Power >= PowerCostPerShoot;
    }
}
