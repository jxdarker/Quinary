using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformCoveringEntity : TossedEntity
{
    public CoveringTile From;
    public CoveringTile To;
    public int TransformRate;
    public int Amount;

    public override void Landing()
    {
        GetComponent<Rigidbody2D>().linearDamping = 10;
        MapManager.Instance.PourLiquid(To, (Vector2Int) (transform.position * 2).RoundToInt(), Amount, x => x == From, 40);
    }
}
