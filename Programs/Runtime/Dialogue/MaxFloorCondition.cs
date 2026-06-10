using UnityEngine;
using System.Linq;

namespace ZetanStudio.Examples
{
    using ConditionSystem;

    public class MaxFloorCondition : Condition
    {
        public int MaxFloor;
        public override bool IsValid => true;

        public override bool IsMet()
        {
            return GameManager.Instance.SaveData.MaxLevel >= MaxFloor;
        }
    }
}