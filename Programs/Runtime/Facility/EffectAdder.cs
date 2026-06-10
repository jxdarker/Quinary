using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectAdder : MonoBehaviour
{
    public EffectInstance EffectInstance;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var ee = collision.GetComponent<EffectableEntity>();
        if(ee != null) ee.ProlongEffect(EffectInstance);
    }

}
