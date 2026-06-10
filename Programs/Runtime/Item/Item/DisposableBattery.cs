using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisposableBattery : Tossable, ICanInteract
{
    public GameObject LoadFeedback;
    public int PowerSupply;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            var holding = player.GetComponent<PlayerInventory>().MainHoldingItem;
            if (holding.ShouldDisplayPowerBar())
            {
                ItemStack.Cost(ref player.GetComponent<PlayerInventory>().OffHoldingItem, 1);
                Instantiate(LoadFeedback, player.transform.position, Quaternion.identity);
                holding.SetPower(PowerSupply, PowerSupply);
            }
            Instantiate(LoadFeedback, player.transform.position, Quaternion.identity);
        }
        else base.UseStart(hand, stack, player);
    }
    public bool CanInteractWith(ItemStack item, ItemStack target, GameObject user)
    {
        return target.definition is IHasPower;
    }

    public void InteractWith(ItemStack item, ItemStack target, GameObject user)
    {
        if (target.ShouldDisplayPowerBar())
        {
            Instantiate(LoadFeedback, user.transform.position, Quaternion.identity);
            target.SetPower(PowerSupply, PowerSupply);
        }
    }
}
