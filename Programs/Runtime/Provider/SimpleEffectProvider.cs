using CharlieMadeAThing.NeatoTags.Core;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SimpleEffectProvider : IProvider<EffectInstance>
{
    public Effect Effect;
    public float Time;
    public EffectInstance Get()
    {
        return new EffectInstance(Effect, Time);
    }
}
