using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractShootable : ItemDefinition, IShootable, IQuickSlotUsable
{
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            var scope = stack.GetPartDefinition<Sight>();
            if (scope != null)
            {
                CameraController.Instance.Magnification += Magnificant(stack);
                player.GetComponent<PlayerSense>().RecalculateSense();
                player.GetComponent<PlayerSense>().Visible = scope.VisibleObject;
            }
        }
    }
    public virtual void UseEnd(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            var scope = stack.GetPartDefinition<Sight>();
            if (scope != null)
            {
                CameraController.Instance.Magnification -= Magnificant(stack);
                player.GetComponent<PlayerSense>().RecalculateSense();
            }
        }
    }
    public virtual void HoldStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            CameraController.Instance.Reticle.SetSprite(GetReticle(stack));
        }
        ShootHandler.Get(player).gameObject.SetActive(true);
        ShootHandler.Get(player).Initialize(stack, player);

        var dot = GetDot(stack);
        if (dot != null) ShootHandler.Get(player).DotFeedback = Instantiate(dot);
    }
    public virtual void HoldEnd(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            CameraController.Instance.Reticle.SetSprite(null);
        }
        ShootHandler.Get(player).gameObject.SetActive(false);

        var dot = ShootHandler.Get(player).DotFeedback;
        if (dot != null) Destroy(dot);
    }
    /*
     * Shootable
     */
    public abstract void Shoot(ItemStack stack, GameObject shooter);
    /*
     * Ranged Weapon
     */
    public abstract float GetProjectileSpeed(ItemStack stack);
    public abstract float GetTimeBetweenShoot(ItemStack stack, GameObject player);
    public abstract float GetDelayBeforeShoot(ItemStack stack);
    public abstract GameObject GetProjectile(ItemStack stack);
    public virtual bool CanShoot(ItemStack stack, GameObject player)
    {
        return true;
    }
    public virtual int Magnificant(ItemStack stack)
    {
        return 4;
    }
    public virtual Sprite GetReticle(ItemStack stack)
    {
        return null;
    }
    public virtual GameObject GetDot(ItemStack stack)
    {
        return null;
    }
    protected virtual IEnumerable<GameObject> CreateProjectile(ItemStack stack, GameObject shooter, ShootHandler handler)
    {
        var startpos = handler.transform.position;
        var startrot = handler.transform.rotation;
        var projectile = Instantiate(GetProjectile(stack), startpos, shooter.transform.rotation);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = GetProjectileSpeed(stack) * startrot.QuatToDir();
        if (projectile.GetComponent<TrackingBulletEntity>()) projectile.GetComponent<TrackingBulletEntity>().target = handler.target.transform;
        yield return projectile;
    }
    protected abstract void PlayShootFeedback(ItemStack stack, GameObject actor);
    protected virtual void UpdateAmmo(ItemStack stack)
    {

    }
}
