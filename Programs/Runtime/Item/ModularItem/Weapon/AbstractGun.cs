using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class AbstractGun : AbstractShootable, IDischargable
{
    /*
     * Gun
     */
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            var scope = stack.GetPartDefinition<Sight>();
            if (scope != null)
            {
                CameraController.Instance.Magnification += Magnificant(stack);
                player.GetComponent<PlayerSense>().RecalculateSense();
                player.GetComponent<PlayerSense>().Visible = scope.VisibleObject;
                CameraController.Instance.SetVisibleLayer(scope.VisibleObject);
            }
        }
        else
        {
            DischargeStart(stack, player);
        }
    }
    public override void UseEnd(Hand hand, ItemStack stack, GameObject player)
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
        else
        {
            DischargeEnd(stack, player);
        }
    }
    /*
     * IDischargable
     */
    public void DischargeStart(ItemStack stack, GameObject player)
    {
        ShootHandler.Get(player).StartContinuousShoot();
    }
    public void DischargeEnd(ItemStack stack, GameObject player)
    {
        ShootHandler.Get(player).StopContinuousShoot();
    }
    public override void Shoot(ItemStack stack, GameObject shooter)
    {
        shooter.GetComponent<Animator>().SetTrigger("Shoot");
        GameManager.Instance.SetItemStackCooldown(stack, GetTimeBetweenShoot(stack, shooter));
        CreateProjectile(stack, shooter, ShootHandler.Get(shooter));
        PlayShootFeedback(stack, shooter);
        ApplyRecoilForce(stack, shooter);
        UpdateAmmo(stack);
    }
    public virtual void ApplyRecoilForce(ItemStack stack, GameObject shooter)
    {
        //«á®y¤O
        var magnitude = Random.Range(-400, -300);
        shooter.GetComponent<Rigidbody2D>().AddForce(magnitude * FacingUtilities.ObjToDir(shooter));
    }
}