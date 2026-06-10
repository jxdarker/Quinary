using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileGenerator : MonoBehaviour
{
    public GameObject projectile;
    public DamageType type;
    public int amount;
    public int period;
    private int _counter;
    public void FixedUpdate()
    {
        if (_counter < period)
        {
            _counter++;
        }
        else
        {
            _counter = 0;
            var go = Instantiate(projectile, transform.position + new Vector3(0,1,0), Quaternion.identity);
            go.GetComponent<Rigidbody2D>().linearVelocity = new Vector3(0, 5, 0);
            go.GetComponent<TestBulletEntity>().type = type;
            go.GetComponent<TestBulletEntity>().amount = amount;
        }
    }
}
