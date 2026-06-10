using UnityEngine;
using System.Linq;

namespace ZetanStudio.Examples
{
    using ConditionSystem;
    public class ItemSlotCondition : Condition
    {
        public ItemDefinition ItemNeed;
        public string SlotName;
        public int MaxStability;
        public override bool IsValid => ItemNeed != null && SlotName != "";

        public override bool IsMet()
        {
            var itemstack = ClientController.Instance.GetComponent<IItemStorageUI>()?.GetItemSlot(SlotName);
            var condition1 = itemstack is IModular im && im.GetStabilityAndMesatude(itemstack).stability <= MaxStability;
            return itemstack != null && itemstack.definition == ItemNeed && condition1;
        }
    }
}