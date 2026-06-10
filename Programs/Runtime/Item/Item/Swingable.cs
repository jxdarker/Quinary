using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Swingable : AbstractSwingable
{
    public int Damage;
    public Sector Sector;
    public float SwingSpeed;
    public GameObject SlashFeedback;
    public float KnockbackForce;
    public override void OnHit(ItemStack stack, GameObject hitter, Collider2D hitted)
    {
        if (hitted.GetComponent<HealthEntity>())
        {
            var result = hitted.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Sharp, GetDamage(stack)), hitter);
            if (result.IsImpact() && KnockbackForce != 0f) ApplyKnockbackForce(stack, hitted.gameObject, hitter);
        }
    }
    public override float GetSwingSpeed(ItemStack stack) => SwingSpeed;

    public override Sector GetSwingSector(ItemStack stack) => Sector;
    
    public int GetDamage(ItemStack stack) => Damage;

    public override GameObject SwingFeedback(ItemStack stack, GameObject actor)
    {
        return SlashFeedback;
    }
    public virtual void ApplyKnockbackForce(ItemStack stack, GameObject hitter, GameObject hitted)
    {
        hitted.GetComponent<Rigidbody2D>().AddForce(KnockbackForce * FacingUtilities.ObjToDir(hitter));
    }
}
