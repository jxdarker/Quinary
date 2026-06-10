using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CooldownUsable : ItemDefinition, IQuickSlotUsable
{
    public GameObject UseFeedback;
    public float Cooldown;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (!stack.isOnCooldown())
        {
            Instantiate(UseFeedback, player.transform.position, Quaternion.identity);
            GameManager.Instance.SetItemStackCooldown(stack, Cooldown);
        }
    }
}
