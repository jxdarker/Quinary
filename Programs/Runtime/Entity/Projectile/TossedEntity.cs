using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Entity;

public class TossedEntity : SerializedMonoBehaviour, IHasAssaulter
{
    public int FlyingTime;
    public GameObject Assaulter { get; set; }

    protected virtual void FixedUpdate()
	{
        if (FlyingTime > 0) FlyingTime--;
        else if (FlyingTime == 0)
        {
            FlyingTime = -1;
            Landing();
        }
    }
	public virtual void Landing()
    {
        GetComponent<Rigidbody2D>().linearDamping = 10;
    }
}
