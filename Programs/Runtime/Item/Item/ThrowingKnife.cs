using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowingKnife : Swingable, IThrowable
{
    public GameObject GameObjectThrowOut;
    public GameObject ThrowFeedback;
    public override void UseTick(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand)
        {
            Debug.Log("main");
            player.GetComponent<ActionEntity>().TryStartAction(Swing(stack, player), MoveStatusEnum.None);
        }
        else
        {
            Debug.Log("off");
            var ClickPos = player.GetComponent<PlayerInputEntity>().MouseWorldPos;
            player.GetComponent<ActionEntity>().TryStartAction(Throw(stack, ClickPos - (Vector2)player.transform.position, player));
        }
    }
    public virtual IEnumerator Throw(ItemStack stack, Vector2 direction, GameObject shooter)
    {
        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));

        ShootHandler.Get(shooter).Throw(direction, GameObjectThrowOut, shooter);
        shooter.GetComponent<Animator>().SetTrigger("Throw");
        Instantiate(ThrowFeedback, shooter.transform.position, Quaternion.identity);
        ItemStack.Cost(ref shooter.GetComponent<PlayerInventory>().MainHoldingItem, 1);
        shooter.GetComponent<PlayerInventory>().ConsumeHoldingItem(Hand.OffHand, 1);

        yield return new WaitUntil(() => shooter.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Idle"));
    }
}
