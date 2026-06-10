using DunGen;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class KeyCard : FacilityEventItem
{
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var facility = PlayerInputEntity.GetInteractFacility(player);
        if (hand == Hand.MainHand && facility && facility.Fsm.ActiveState.Transitions.Select(x => x.EventName == EventName).Count() != 0 && stack.tags.GetTag<KeyTag>().password == facility.GetComponent<DoorFacility>().password)
        {
            if (Feedback != null) Instantiate(Feedback, player.transform.position, Quaternion.identity);
            var pae = player.GetComponent<PlayerActionEntity>();
            pae.TryStartProgressAction(ProgressTime, SendEvent, canInterrupt, canCancel, maxMoveStatus);

            void SendEvent()
            {
                if (ConsumeItem) player.GetComponent<PlayerInventory>().ConsumeItem(this, 1);
                facility.SendEvent(EventName);
            }
        }
    }
}
