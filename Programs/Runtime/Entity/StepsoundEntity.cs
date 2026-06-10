using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StepsoundEntity : MonoBehaviour
{
    public float RunThresholdSpeed;
    protected float _counter;
    public virtual void FixedUpdate()
    {
        var speed = GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        var time = 2.5f / GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        if (_counter > time)
        {
            WorldFeedbackController.Instance.PlayStepSound(transform.position, speed > RunThresholdSpeed, false, false);
            _counter = 0;
        }
        _counter += Time.fixedDeltaTime;
    }
}
