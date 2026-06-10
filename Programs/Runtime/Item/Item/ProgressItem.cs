using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProgressItem : ItemDefinition, IQuickSlotUsable
{
    public bool CanInterrupted = true;
    public bool CanCanceled = true;

    public MoveStatusEnum MaxMoveStatus;
    public bool CanMoveViewAngle;

    public float ProgressTime;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        player.GetComponent<ActionEntity>().TryStartProgressAction(ProgressTime, () => OnProgressEnd(hand, stack, player), CanInterrupted, CanCanceled, MaxMoveStatus);
    }

    public abstract void OnProgressEnd(Hand hand, ItemStack stack, GameObject player);
}
