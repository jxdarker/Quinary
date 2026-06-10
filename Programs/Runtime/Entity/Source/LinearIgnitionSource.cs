using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using TExtended;
using UnityEngine;
using UnityEngine.Tilemaps;

public class LinearIgnitionSource : MonoBehaviour
{
    float width = 1f;
    float length = 8;
    public void FixedUpdate()
    {
        float angle = transform.rotation.QuatToRotZ();

        var center = (Vector2)transform.position + new Vector2(0, length / 2).MMRotate(angle);
        var size = new Vector2(width, length);
        var inBox = Physics2D.OverlapBoxAll(center, size, transform.rotation.QuatToRotZ());

        foreach (var c in inBox)
        {
            if (c.GetComponent<IFlammable>() != null)
            {
                c.GetComponent<IFlammable>().Ignite();
            }
        }

        var start = MapManager.Instance.fire.WorldToCell(transform.position);
        var end = MapManager.Instance.fire.WorldToCell((Vector2)transform.position + new Vector2(0, length).MMRotate(angle));

        MapManager.Instance.IgniteTile(RectUtils.GetLine(start, end));
    }
}
