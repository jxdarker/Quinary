using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorOfRetaliationPrincess : Swingable
{
    public override void OnHit(ItemStack stack, GameObject hitter, Collider2D hitted)
    {
        if (hitted.gameObject.layer == LayerMask.NameToLayer("Projectile"))
        {
            hitted.attachedRigidbody.linearVelocity = hitter.ObjToDir() * hitted.attachedRigidbody.linearVelocity.magnitude;
            hitted.transform.rotation = hitter.transform.rotation;
        }
    }
}
