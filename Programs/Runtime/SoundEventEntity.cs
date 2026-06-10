using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEventEntity : SerializedMonoBehaviour
{
    public Dictionary<string, IProvider<AudioClip>> SoundEventFeedbacks;
    public void SoundEvent(string sound)
    {
        if (SoundEventFeedbacks.ContainsKey(sound))
        {
            var ac = SoundEventFeedbacks[sound];
            GetComponent<AudioSource>().PlayOneShot(ac.Get());
        }
    }
}
