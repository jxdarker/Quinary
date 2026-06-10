using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TraumaChalkEntity : EntityBase
{
    public List<Sprite> Preference;
    protected override void Start()
    {
        transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Preference[Random.Range(0, 3)];
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        var effectable = collision.GetComponent<EffectableEntity>();
        if (effectable != null)
        {
            effectable.ProlongEffect(Effect.GetEffect("Cursed"), 3);
            Destroy(gameObject);
        }
    }
}
