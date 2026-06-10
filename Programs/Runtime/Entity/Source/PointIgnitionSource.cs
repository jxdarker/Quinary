using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using TExtended;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PointIgnitionSource : MonoBehaviour
{
    public void FixedUpdate()
    {
        var inCircle = Physics2D.OverlapCircleAll(transform.position, 1);

        foreach (var c in inCircle)
        {
            if (c.GetComponent<IFlammable>() != null)
            {
                c.GetComponent<IFlammable>().Ignite();
            }
        }
        /*
         * ³B²zTile
         */
        MapManager.Instance.IgniteTile(new List<Vector3Int>() { RoundToVector3Int(transform.position * 2) });
    }
    private Vector3Int RoundToVector3Int(Vector2 input)
    {
        return new Vector3Int(Mathf.RoundToInt(input.x), Mathf.RoundToInt(input.y), 0);
    }
}
