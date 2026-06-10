using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//傷害冷卻 而不是累積一定時間後傷害
public class PersistentDamageSource : SerializedMonoBehaviour
{
    public float DamageTime;
    public DamageSource Source;

    public Dictionary<HealthEntity, Coroutine> Coroutines = new();

    public virtual void OnTriggerStay2D(Collider2D collision)
    {
        var he = collision.GetComponent<HealthEntity>();
        if (he)
        {
            TryAddPersistentDamageCoroutine(he);
        }
    }
    public void TryAddPersistentDamageCoroutine(HealthEntity gameObject)
    {
        if (!Coroutines.TryGetValue(gameObject, out _)) Coroutines[gameObject] = StartCoroutine(Countdown(gameObject));
    }
    protected IEnumerator Countdown(HealthEntity gameObject)
    {
        gameObject.Damage(Source);
        float counter = 0;
        while (counter <= DamageTime)
        {
            counter += Time.fixedDeltaTime;
            yield return null;
        }
        Coroutines.Remove(gameObject);
    }
}
