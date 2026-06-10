using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class GameObjectExtensions
{
    public static void TriggerSoundEvent(this GameObject gameObject, string eventName)
    {
        gameObject.GetComponent<SoundEventEntity>()?.SoundEvent(eventName);
    }
}
