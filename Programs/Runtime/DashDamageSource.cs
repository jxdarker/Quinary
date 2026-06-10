using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashDamageSource : PersistentDamageSource
{
    private List<Collider2D> _temp = new();
    public override void OnTriggerStay2D(Collider2D collision)
    {
        var he = collision.GetComponent<HealthEntity>();
        var rb = collision.GetComponent<Rigidbody2D>();
        int b = rb ? rb.GetContacts(_temp) : -1;

        if (he)
        {
            if (rb && _temp.Exists(x => x.gameObject.layer == LayerMask.NameToLayer("Wall")))
            {
                TryAddPersistentDamageCoroutine(he);
            }
            else
            {
                TryAddPersistentDamageCoroutine(he);
            }
        }

    }
}
