using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowedEntity : MonoBehaviour
{
    public Vector2 Force;
    public int turnTime;
    public int counter;
    public void FixedUpdate()
    {
        if (counter < turnTime) counter++;
        else GetComponent<Rigidbody2D>().AddForce(Force);
    }
}
