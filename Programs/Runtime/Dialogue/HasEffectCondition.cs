using UnityEngine;

namespace ZetanStudio.Examples
{
    using ConditionSystem;

    public class HasEffectCondition : Condition
    {
        public Effect Effect;
        public float MinTime;

        public override bool IsValid => Effect != null;

        public override bool IsMet()
        {
            return GameManager.Instance.Player.GetComponent<EffectableEntity>().HasEffect(Effect);
        }
    }
}