using Destructible2D;
using FunkyCode;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallLightCollider2D : LightCollider2D
{
    bool InLight(D2dRect d2drect, Light2D light)
    {
        var matrix = MapManager.Instance.wall.GetComponent<D2dDestructibleRenderer>().PixelToWorldMatrix;
        var min = matrix.MultiplyPoint(new(d2drect.MinX, d2drect.MinY, 0));
        var max = matrix.MultiplyPoint(new(d2drect.MaxX, d2drect.MaxY, 0));
        Rect rect = new();
        rect.min = min;
        rect.max = max;

        var lightrect = light.transform2D.WorldRect;
        return rect.Overlaps(lightrect);
    }
}
