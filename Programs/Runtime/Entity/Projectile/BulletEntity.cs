using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Destructible2D;
using Entity;
using CharlieMadeAThing.NeatoTags.Core;

public class BulletEntity : LifeTimeEntity, IHasAssaulter
{
    public int Knockback;
    public DamageType Type;
    public float SpeedDamageFactor;
    public int Damage;
    public bool Destruct;

    [ShowIf("Destruct")]
    public Vector2 Size;
    [ShowIf("Destruct")]
    public Texture2D AlphaShape;
    public string AttackedSoundEvent = "OnHit";
    public LayerMask mask;
    public NeatoTag Tag;
    public IProvider<EffectInstance> EffectInstanceProvider;
    public GameObject Assaulter { get; set; }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.isTrigger) return;
        if (collision.gameObject.GetComponent<HealthEntity>() && (!Tag || collision.gameObject.HasTag(Tag)))
        {
            OnTouchEntity(collision.gameObject);
        }
        else if (mask == (mask | (1 << collision.gameObject.layer)))
        {
            OnTouch(collision.gameObject);
        }
    }
    public void OnTouch(GameObject touched)
    {
        if (Destruct) D2dQuinaryUtilities.Paint(touched.GetComponent<D2dDestructible>(), D2dDestructible.PaintType.Cut, transform.position, Size, null, AlphaShape);
        touched.GetComponent<SoundEventEntity>()?.SoundEvent(AttackedSoundEvent);
        Destroy(gameObject, 0.01f);
    }
    public void OnTouchEntity(GameObject touched)
    {
        var result = touched.GetComponent<HealthEntity>().Damage(new DamageSource(Type, DamageFromSpeed() + Damage), gameObject);
        if (result.IsImpact())
        {
            OnTouch(touched);
        }
    }
    public int DamageFromSpeed()
    {
        return Mathf.RoundToInt(GetComponent<Rigidbody2D>().linearVelocity.magnitude * SpeedDamageFactor);
    }
    public void Update()
    {
        if(GetComponent<Rigidbody2D>().linearVelocity.magnitude != 0) transform.rotation = GetComponent<Rigidbody2D>().linearVelocity.DirToQuat();   
    }
}
