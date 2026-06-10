using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class PowerCell : SimplePart
    {
        public float FuelConsumeRate;
        public float PowerGenerateRate;
        public Dictionary<FuelType, float> FuelEffeciency; //指吃了能夠提供多少燃料值
        //public List<DamageType> DebuffDamageSource; 每n秒受到一次傷害
        public SimpleEffectProvider Debuff;
    }
}