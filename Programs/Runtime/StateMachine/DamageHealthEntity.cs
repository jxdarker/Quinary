using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class DamageHealthEntity : FsmStateAction
    {
        public FsmGameObject victim;
        public FsmEnum Type;
        public FsmInt Amount;

        public override void Reset()
        {
            victim = null;
            Type.EnumType = typeof(DamageType);
            Type.Value = DamageType.Radiation;
            Amount = 0;
        }

        public override void OnEnter()
        {
            victim.Value.GetComponent<HealthEntity>().Damage(new DamageSource((DamageType)Type.Value, Amount.Value), Owner);
            Finish();
        }
    }
}