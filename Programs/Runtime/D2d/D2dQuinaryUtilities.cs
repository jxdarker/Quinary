using CW.Common;
using Destructible2D;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class D2dQuinaryUtilities
{
    public static void PaintAll(D2dDestructible.PaintType paint, Vector2 position, Vector2 size, Texture2D ColorShape, Texture2D AlphaShape, int layerMask = -1)
    {
        PaintAll(paint, position, size, Random.Range(0f, 360f), new D2dShape(ColorShape, AlphaShape), Color.white, layerMask);
    }
    public static void PaintAll(D2dDestructible.PaintType paint, Vector2 position, Vector2 size, float angle, D2dShape shape, Color tint, int layerMask = -1)
    {
        var d2d = D2dDestructible.FirstInstance;

        for (var i = D2dDestructible.InstanceCount - 1; i >= 0; i--)
        {
            Paint(d2d, paint, position, size, angle, shape, tint);
            d2d = d2d.NextInstance;
        }
    }
    public static void Paint(D2dDestructible d2d, D2dDestructible.PaintType paint, Vector2 position, Vector2 size, Texture2D ColorShape, Texture2D AlphaShape, int layerMask = -1)
    {
        Paint(d2d, paint, position, size, Random.Range(0f, 360f), ColorShape, AlphaShape, layerMask);
    }
    public static void Paint(D2dDestructible d2d, D2dDestructible.PaintType paint, Vector2 position, Vector2 size, float angle, Texture2D ColorShape, Texture2D AlphaShape, int layerMask = -1)
    {
        Paint(d2d, paint, position, size, angle, new D2dShape(ColorShape, AlphaShape), Color.white, layerMask);
    }
    public static void Paint(D2dDestructible d2d, D2dDestructible.PaintType paint, Vector2 position, Vector2 size, float angle, D2dShape shape, int layerMask = -1)
    {
        Paint(d2d, paint, position, size, angle, shape, Color.white, layerMask);
    }
    public static void Paint(D2dDestructible d2d, D2dDestructible.PaintType paint, Vector2 position, Vector2 size, float angle, D2dShape shape, Color tint, int layerMask = -1)
    {
        if (d2d && CwHelper.IndexInMask(d2d.gameObject.layer, layerMask))
        {
            d2d.PaintQ(paint, D2dStamp.CalculateMatrix(position, size, angle), shape, tint);
        }
    }
}
