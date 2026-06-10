using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionEventEntity : MonoBehaviour
{
    public event Action<Collision2D> Collision;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Collision?.Invoke(collision);
    }
}
