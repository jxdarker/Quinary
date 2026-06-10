using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBulletEntity : BulletEntity
{
    public DamageType type;
    public int amount;
    public void OnTriggerEnter2D(Collider2D touched)
    {
        if (touched.gameObject.GetComponent<HealthEntity>() != null)
        {
            touched.GetComponent<SoundEventEntity>()?.SoundEvent(AttackedSoundEvent);
            touched.gameObject.GetComponent<HealthEntity>().Damage(new DamageSource(type, amount), gameObject);
            Destroy(gameObject);
        }
    }
}
