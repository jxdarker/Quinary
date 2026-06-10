using Sirenix.OdinInspector;
using UnityEngine;

namespace ItemLabels
{
    public class ConsumableLabel : ItemLabel 
    {
        public FuelType FuelType;

        public int DamageChange;
        public int PowerChange;
        public int FuelChange;

        public IProvider<EffectInstance>[] EffectsProlong;
        public IProvider<EffectInstance>[] EffectsShorten;

        [AssetSelector(Paths = "Assets/Quinary/Prefab/Feedback")]
        public GameObject Feedback;
    }
}