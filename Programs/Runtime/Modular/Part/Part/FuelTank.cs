using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class FuelTank : SimplePart
    {
        public int FuelCapacity;
        public int Weight;
        public FuelType ValidFuelType; //指可以吃的
        public float FuelWeightPercentage; //燃料越多重量增加的比例
        public List<DamageType> DebuffDamageSource;
        public int DebuffDamageThreshold;
        public SimpleEffectProvider Debuff;
    }
}