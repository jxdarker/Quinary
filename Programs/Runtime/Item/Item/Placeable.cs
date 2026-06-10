using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//不可移動視角
public class Placeable : ProgressItem
{
    public GameObject PlacedObject;
    public bool PlaceOnWall;
    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.MainHand && IsValidPosition(stack, GetPlacePosition(player), player))
        {
            player.GetComponent<ActionEntity>().TryStartProgressAction(ProgressTime, () => OnProgressEnd(hand, stack, player), true, true, MoveStatusEnum.None);

        }
    }

    public override void OnProgressEnd(Hand hand, ItemStack stack, GameObject placer)
    {
        var placeable = Instantiate(PlacedObject, GetPlacePosition(placer), placer.transform.rotation);

        var commandable = placeable.GetComponent<CommandableEntity>();
        if (commandable != null) {
            commandable.SetOwner(placer);
            //commandable.AddVisionaryCommand();
        }
    }
    public bool IsValidPosition(ItemStack stack, Vector2 pos, GameObject placer)
    {
        return true;
    }

    public Vector2 GetPlacePosition(GameObject placer)
    {
        var dir = Vector2Extension.DegToVec(placer.transform.rotation.eulerAngles.z);
        var n = dir.normalized;
        var startpos = new Vector3(n.x, n.y, 0) * 2;
        return placer.transform.position + startpos;
    }
}
