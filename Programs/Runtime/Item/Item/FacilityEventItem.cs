using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class FacilityEventItem : ItemDefinition, IQuickSlotUsable
{
    public string EventName;
    public float ProgressTime;
    public bool ConsumeItem;
    public bool canInterrupt;
    public bool canCancel;
    public MoveStatusEnum maxMoveStatus;
    public GameObject Feedback;
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        var facility = PlayerInputEntity.GetInteractFacility(player);
        if (hand == Hand.MainHand && facility && facility.Fsm.ActiveState.Transitions.Select(x => x.EventName == EventName).Count() != 0)
        {
            if (Feedback!= null) Instantiate(Feedback, player.transform.position, Quaternion.identity);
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
