using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//設計來投出的 左手拿要投出的液體 模式選擇投出多少
public class FragileFluidContainer : Tossable, IQuickSlotUsable, IHasMode
{
    public int FluidCapacity;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var pi = player.GetComponent<PlayerInventory>();
        if (hand == Hand.MainHand && pi.OffHoldingItem?.definition is FluidDefinition && pi.OffHoldingItem.amount >= pi.ModeIndex)
        {
            var ClickPos = player.GetComponent<PlayerInputEntity>().MouseWorldPos;
            player.GetComponent<ActionEntity>().TryStartAction(Toss(stack, ClickPos - (Vector2)player.transform.position, player));
            ItemStack.Cost(ref pi.MainHoldingItem, 1);
            ItemStack.Cost(ref pi.OffHoldingItem, pi.ModeIndex);
        }
    }
    public override void InitializeProjectile(GameObject projectile, ItemStack stack, GameObject player)
    {
        var go = projectile.GetComponent<FragileFluidContainerEntity>();
        var ffc = stack.definition as FragileFluidContainer;
        go.fluid = player.GetComponent<PlayerInventory>().MainHoldingItem.definition as FluidDefinition;
        go.Amount = player.GetComponent<PlayerInventory>().ModeIndex + 1;
    }
    public Sprite GetModeIcon(int index)
    {
        return null;
    }

    public int ModeCount()
    {
        return 3; //1liter 2liter 3liter
    }
}
