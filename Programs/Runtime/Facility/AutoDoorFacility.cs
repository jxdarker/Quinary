using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoDoorFacility : MonoBehaviour
{
    public float CloseTime;

    public void FixedUpdate()
    {
        var animator = GetComponent<Animator>();
        if (CloseTime > 0f) 
        {
            CloseTime -= Time.fixedDeltaTime;
            animator.SetTrigger("Open");
            animator.ResetTrigger("Close");
        }
        else
        {
            animator.SetTrigger("Close");
            animator.ResetTrigger("Open");
        }
    }
    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Entity") || collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            CloseTime = 5;
        }
    }
}
