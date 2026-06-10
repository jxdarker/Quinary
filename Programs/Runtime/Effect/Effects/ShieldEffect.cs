using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EffectInstance;

namespace Effects
{
    public class ShieldEffect : StatusModifyEffect
    {
        public int MaxShieldCharge;
        public float ShieldChargeSpeed;
        public float ShieldRegenPause;
        public List<DamageType> DefensableDamage;
        public GameObject OnShieldGenFeedback;
        public GameObject OnDefenseFeedback;
        public GameObject OnShieldBreakFeedback;
        public override void OnStart(EffectableEntity gameObject, EffectInstance instance)
        {
            gameObject.GetComponent<HealthEntity>().OnAttacked += TryDefense;
            var sh = ShieldHandler.Get(gameObject.gameObject);
            sh.Set(MaxShieldCharge, ShieldChargeSpeed, ShieldRegenPause);
            instance.handler = new ShieldEffectHandler(MaxShieldCharge, instance);
            sh.OnShieldChargeChange += ((ShieldEffectHandler)(instance.handler)).ChangeAlphaOfShield;
        }
        public override void OnEnd(EffectableEntity gameObject, EffectInstance instance)
        {
            gameObject.GetComponent<HealthEntity>().OnAttacked -= TryDefense;
            var sh = ShieldHandler.Get(gameObject.gameObject);
            sh.Stop();
            sh.OnShieldChargeChange -= ((ShieldEffectHandler)(instance.handler)).ChangeAlphaOfShield;
        }

        public void TryDefense(HealthEntity entity, DamageSource source)
        {
            var handler = ShieldHandler.Get(entity.gameObject);
            handler.Defense(ref source.amount);
        }
        private class ShieldEffectHandler : EffectHandler
        {
            public int MaxShieldCharge;
            public ShieldEffectHandler(int MaxShieldCharge, EffectInstance instance) : base(instance)
            {
                this.MaxShieldCharge = MaxShieldCharge;
            }
            public void ChangeAlphaOfShield(int Charge)
            {
                float ration = (float)Charge / MaxShieldCharge;
                instance.DuringEffectFeedback.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, ration);
            }
        }
    }
}
