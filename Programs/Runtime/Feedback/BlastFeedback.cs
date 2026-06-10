using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;
using Destructible2D;

public class BlastFeedback : SerializedMonoBehaviour
{
    public float radius;
    public BlastType blasttype;
    public List<EffectInstance> effects = new();
    public List<DamageSource> damages = new();
    public float KnockbackForce = 20f;
    private List<Collider2D> _list = new();

    public bool Destruct;
    [ShowIf("Destruct")]
    public Vector2 Size;
    [ShowIf("Destruct"), AssetSelector(Paths = "Assets/Quinary/Textures/Destructible")]
    public Texture2D AlphaShape;
    public void Start()
    {
        Physics2D.OverlapCircle(transform.position, radius, PhysicsUtilities.DontUseTrigger, _list);

        foreach (var c in _list)
        {
            var dir = c.transform.position - transform.position; //炸彈指向被波及物的向量
            var percentage = 1 - (dir.magnitude / radius); //受到的傷害比例

            var hit = Physics2D.Raycast(transform.position, dir, radius, LayerMask.GetMask("Wall", "Bunker"));

            if (hit.collider != null)
            {
                percentage = Mathf.Max(percentage - blasttype switch
                {
                    BlastType.FullyBlockable => 0f,
                    BlastType.PartiallyBlockable => 0.3f,
                    _ => 1f,
                }, 0f);
            }

            ProlongEffects(c.gameObject.GetComponent<EffectableEntity>(), effects, percentage);
            PoseDamages(c.gameObject.GetComponent<HealthEntity>(), damages, percentage);
            if (c.GetComponent<MoveEntity>() != null) c?.attachedRigidbody?.AddForce(dir * percentage * KnockbackForce * 10);
            else c?.attachedRigidbody?.AddForce(dir * percentage * KnockbackForce);
        }

        if (Destruct) D2dQuinaryUtilities.PaintAll(D2dDestructible.PaintType.Cut, transform.position, Size, null, AlphaShape);
    }
    protected void ProlongEffects(EffectableEntity entity, List<EffectInstance> effects, float percentage)
    {
        if (percentage <= 0f || entity == null) return;
        foreach (var effect in effects)
        {
            entity.ProlongEffect(effect.effect, Mathf.CeilToInt(effect.duration * percentage));
        }
    }
    protected void PoseDamages(HealthEntity entity, List<DamageSource> damages, float percentage)
    {
        if (percentage <= 0f || entity == null) return;
        foreach (var damage in damages)
        {
            var posedamage = new DamageSource(damage.type, Mathf.CeilToInt(damage.amount * percentage));
            entity.Damage(posedamage, gameObject);
        }
    }
}
