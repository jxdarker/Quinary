using Parts;
using System.Collections.Generic;
using UnityEngine;

public class DanmakuGenerator : CooldownUsable
{
    public bool IntervalCenteredShoot; //若true offhand使用時 玩家面對位置改為兩子彈中心 例如 十 變為 乂
    public GameObject BulletGenerator;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (!stack.isOnCooldown())
        {
            Instantiate(UseFeedback, player.transform.position, Quaternion.identity);

            var intervalCentered = IntervalCenteredShoot && hand == Hand.OffHand;
            Instantiate(BulletGenerator, player.transform.position, player.transform.rotation);

            GameManager.Instance.SetItemStackCooldown(stack, Cooldown);
        }
    }
}
