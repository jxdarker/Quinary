using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSoundFacility : MonoBehaviour
{
    public MMF_Player MoveSoundFeedback;
    public float SoundSpeedThreshold;
    public void FixedUpdate()
    {
        var speed = GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        if (speed > SoundSpeedThreshold && !MoveSoundFeedback.IsPlaying)
        {
            MoveSoundFeedback.PlayFeedbacks();
        }
        else
        {
            MoveSoundFeedback.StopFeedbacks();
        }
    }
}
