using UnityEngine;

public class SimpleAudioProvider : IProvider<AudioClip>
{
    public AudioClip Clip;
    public AudioClip Get()
    {
        return Clip;
    }
}
