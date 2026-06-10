using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaultyLaserFacility : MonoBehaviour
{
    public LineRenderer line => GetComponent<LineRenderer>();
    public GameObject hitted;
    private float _damageCounter;
    public void FixedUpdate()
    {
        var mask = LayerMask.GetMask("Default", "Door", "Entity", "Wall", "Player");
        var hit = Physics2D.Raycast(transform.position, transform.rotation.QuatToDir(), 100, mask);
        var newhitted = hit.transform?.gameObject;

        line.SetPosition(0, transform.position);
        line.SetPosition(1, hit.point);
        line.widthCurve = AnimationCurve.Constant(0, 1, 0.1f);

        if (newhitted != null)
        {
            if (hitted != newhitted)
            {
                hitted = newhitted;
                _damageCounter = 0f;
            }

            _damageCounter += Time.fixedDeltaTime;

            var he = newhitted.GetComponent<HealthEntity>();
            if (he != null)
            {
                if (_damageCounter >= 1f)
                {
                    OnDamageTick(hitted);
                    _damageCounter = 0f;
                }
            }

            //var stamper = transform.GetChild(0);
            //stamper.position = hit.point;
        }
        else _damageCounter = 0f;
    }
    public void OnDamageTick(GameObject victim)
    {
        victim.GetComponent<HealthEntity>().Damage(new DamageSource(DamageType.Radiation, 3), gameObject);
    }

}
