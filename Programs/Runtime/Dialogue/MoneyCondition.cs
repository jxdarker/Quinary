using UnityEngine;

namespace ZetanStudio.Examples
{
    using ConditionSystem;

    public class MoneyCondition : Condition
    {
        [field: SerializeField]
        public int Money { get; private set; }

        public override bool IsValid => Money > 0;

        public override bool IsMet()
        {
            return GameManager.Instance.Player.GetComponent<PlayerStatus>().Money >= Money;
        }
    }
}