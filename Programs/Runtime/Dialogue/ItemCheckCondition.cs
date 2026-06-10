using UnityEngine;
using System.Linq;

namespace ZetanStudio.Examples
{
    using ConditionSystem;

    public class ItemCheckCondition : Condition
    {
        public ItemDefinition Item;
        public override bool IsValid => Item != null;

        public override bool IsMet()
        {
            return false;
        }
    }
}