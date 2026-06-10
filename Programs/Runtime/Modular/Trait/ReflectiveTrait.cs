using System.Collections;
using UnityEngine;

public class ReflectiveTrait : Trait, IOnWear
{
    public IEnumerator OnWear(GameObject assaulter)
    {
        var time = 0f;
        while (true)
        {
            if (time >= 0.5f)
            {
                Collider2D[] hitColliders = Physics2D.OverlapCircleAll(assaulter.transform.position, 7f);

                foreach (var hitCollider in hitColliders)
                {
                    if (hitCollider.gameObject == assaulter) continue;

                    var effectable = hitCollider.GetComponent<EffectableEntity>();
                    if (effectable != null)
                    {
                        Vector2 direction = hitCollider.transform.position - assaulter.transform.position;
                        RaycastHit2D hit = Physics2D.Raycast(assaulter.transform.position, direction.normalized, direction.magnitude, PhysicsUtilities.DefaultAndWall.layerMask);

                        if (hit.collider != null && hit.collider.gameObject == hitCollider.gameObject)
                        {
                            if (Random.Range(0f, 1f) > 0.1f)
                            {
                                effectable.AddEffect(Effect.GetEffect("Blind"), 3f);
                            }
                        }
                    }
                }
                time = 0f;
            }
            time += Time.fixedDeltaTime;
            yield return null;
        }
    }
}