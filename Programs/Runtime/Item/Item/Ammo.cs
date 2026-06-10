using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo : ItemDefinition, IQuickSlotUsable
{
    public GameObject Projectile;
    public GameObject LoadFeedback;
    public float BaseSpeed;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var shootable = player.GetComponent<PlayerInventory>().HoldingItem(hand.OtherHand());
        Load(shootable, stack, player);
    }
    public virtual void Load(ItemStack shootable, ItemStack ammo, GameObject player)
    {
        var tag = shootable.tags.GetAmmoTag();
        if (shootable.definition is INeedAmmo needAmmo && needAmmo.IsValidAmmo(ammo) && (tag.Ammo == null || tag.Ammo != this))
        {
            ItemStack.Cost(ref player.GetComponent<PlayerInventory>().OffHoldingItem, 1);
            shootable.tags.GetAmmoTag().Ammo = ammo.definition as Ammo;
            Instantiate(LoadFeedback, player.transform.position, Quaternion.identity);
        }
    }
    public virtual IEnumerable<GameObject> InstantialProjectiles(ItemStack stack, GameObject shooter, ShootHandler handler, float velocity)
    {
        var startpos = handler.transform.position;
        var startrot = handler.transform.rotation;
        var ammo = stack.tags.GetAmmoTag().Ammo as Ammo;
        var projectile = Instantiate(ammo.Projectile, startpos, startrot);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = velocity * startrot.QuatToDir();
        yield return projectile;
    }
}
