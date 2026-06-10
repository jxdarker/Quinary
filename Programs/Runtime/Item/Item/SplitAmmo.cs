using System.Collections.Generic;
using UnityEngine;

public class SplitAmmo : Ammo
{
    public float AngleSpread;
    public float SpeedModifier;
    public int Amount;
    public override IEnumerable<GameObject> InstantialProjectiles(ItemStack stack, GameObject shooter, ShootHandler handler, float velocity)
    {
        var originpos = handler.transform.rotation;
        for (int i = 0; i < Amount; i++)
        {
            handler.transform.rotation = originpos;
            var deltaA = Random.Range(-AngleSpread / 2, AngleSpread / 2);
            var startrot = handler.transform.rotation = (handler.transform.rotation.QuatToRotZ() + deltaA).RotZToQuat();
            var startpos = handler.transform.position;

            var ammo = stack.tags.GetAmmoTag().Ammo;
            var projectile = Instantiate(ammo.Projectile, startpos, startrot);
            projectile.GetComponent<Rigidbody2D>().linearVelocity = velocity * SpeedModifier * startrot.QuatToDir();
            yield return projectile;
        }
    }
}
