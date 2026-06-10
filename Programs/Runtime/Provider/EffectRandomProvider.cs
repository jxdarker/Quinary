using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectRandomProvider : IProvider<EffectInstance>
{
    public List<WeightedEffectInstance> EffectInstances;
    public EffectInstance Get()
    {
        return EffectInstances.GetRandomSingle().Effect;
    }
    public struct WeightedEffectInstance : IWeighted
    {
        public int Weight{ get => weight; set => weight = value; }
        [SerializeField]
        [HorizontalGroup("B")]
        private int weight;

        [HorizontalGroup("B")] 
        public EffectInstance Effect;
    }
}
