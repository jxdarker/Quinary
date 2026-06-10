using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntiBulletEntity : LifeTimeEntity
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        var mask = LayerMask.GetMask("Projectile");
        var mask2 = LayerMask.GetMask("Wall", "Door", "Bunker", "ThroughDoor", "Default");
        if (mask == (mask | (1 << collision.gameObject.layer)))
        {
            Debug.Log("touch");
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
        else if (mask2 == (mask2 | (1 << collision.gameObject.layer)))
        {
            Destroy(gameObject);
        }
    }
    public void Update()
    {
        if (GetComponent<Rigidbody2D>().linearVelocity.magnitude != 0) transform.rotation = GetComponent<Rigidbody2D>().linearVelocity.DirToQuat();
    }
}
