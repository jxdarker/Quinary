using Sirenix.OdinInspector;
using UnityEngine;

public class RepairItem : ProgressItem
{
    public RepairType RepairType;
    public int RepairAmount;
    [AssetSelector(Paths = "Assets/Quinary/Prefab/Feedback")]
    public GameObject Feedback;

    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand && IsRepairable(player.GetComponent<PlayerInventory>().MainHoldingItem))
        {
            if (Feedback) Instantiate(Feedback, player.transform.position, Quaternion.identity);
            player.GetComponent<ActionEntity>().TryStartProgressAction(ProgressTime, () => OnProgressEnd(hand, stack, player), true, true);
        }
    }

    public override void OnProgressEnd(Hand hand, ItemStack stack, GameObject player)
    {
        player.GetComponent<PlayerInventory>().MainHoldingItem.UpdateDurability(RepairAmount);
    }
    public bool IsRepairable(ItemStack stack)
    {
        return (stack.definition as IModular).GetRepairableType() == RepairType;
    }
}
