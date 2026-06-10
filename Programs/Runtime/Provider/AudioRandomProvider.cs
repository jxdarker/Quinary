using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioRandomProvider : IProvider<AudioClip>
{
    public AudioClip[] Clips;
    public AudioClip Get()
    {
        return RandomUtilities.GetRandom(Clips);
    }
}
