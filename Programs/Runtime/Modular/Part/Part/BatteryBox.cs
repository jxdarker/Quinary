using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class BatteryBox : SimplePart
    {
        public int PowerCapacity;
        public int Weight;
        public List<DamageType> DebuffDamageSource;
        public int DebuffDamageThreshold;
        public SimpleEffectProvider Debuff;
    }
}