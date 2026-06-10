using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EffectInstance
{
    public Effect effect;
    public float duration;
    [HideInInspector]
    public GameObject DuringEffectFeedback;
    [HideInInspector]
    public bool PauseCountdown;
    [HideInInspector]
    public Coroutine EffectCoroutine;
    [HideInInspector]
    public EffectHandler handler;
    public EffectInstance()
    {

    }
    public EffectInstance(Effect effect, float duration, GameObject DuringEffectFeedback = null, bool PauseCountdown = false, Coroutine EffectCoroutine = null)
    {
        this.effect = effect;
        this.EffectCoroutine = EffectCoroutine;
        this.duration = duration;
        this.DuringEffectFeedback = DuringEffectFeedback;
        this.PauseCountdown = PauseCountdown;
    }
    public class EffectHandler
    {
        protected EffectInstance instance;
        public EffectHandler(EffectInstance instance)
        {
            this.instance = instance;
        }
    }
}
