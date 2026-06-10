using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Vector2IntExtensions
{
    public static Vector2Int ApplyOn(this Vector2Int origin, Vector2Int fix)
    {
        return origin + fix;
    }
    public static Vector2Int ApplyOn(this Vector2Int origin, PortEnum port)
    {
        return ApplyOn(origin, port.ToVector());
    }
    public static void RotateBounds(this ref BoundsInt bounds, int rotation)
    {
        if (rotation < 0)
        {
            rotation += 360;
        }

        rotation = rotation % 360;

        if (rotation == 0)
        {
            return;
        }

        Vector3Int min = bounds.min;
        Vector3Int max = bounds.max;

        BoundsInt rotatedBounds = new BoundsInt();

        if (rotation == 90)
        {
            rotatedBounds.SetMinMax(new Vector3Int(-max.y, min.x, min.z), new Vector3Int(-min.y, max.x, max.z));
        }
        else if (rotation == 180)
        {
            rotatedBounds.SetMinMax(new Vector3Int(-max.x, -max.y, min.z), new Vector3Int(-min.x, -min.y, max.z));
        }
        else if (rotation == 270)
        {
            rotatedBounds.SetMinMax(new Vector3Int(min.y, -max.x, min.z), new Vector3Int(max.y, -min.x, max.z));
        }

        bounds = rotatedBounds;
    }
    public static void RotatePoint(this ref Vector3Int point, int rotation)
    {
        if (rotation < 0)
        {
            rotation += 360;
        }

        rotation = rotation % 360;

        if (rotation == 0)
        {
            return;
        }
        else if (rotation == 90)
        {
            point = new Vector3Int(-point.y, point.x, point.z);
        }
        else if (rotation == 180)
        {
            point = new Vector3Int(-point.x, -point.y, point.z);
        }
        else if (rotation == 270)
        {
            point = new Vector3Int(point.y, -point.x, point.z);
        }
    }
    public static void RotateAndShiftBounds(this ref BoundsInt bounds, Vector3Int shift, int rotation)
    {
        bounds.RotateBounds(rotation);
        bounds.SetMinMax(new Vector3Int(bounds.xMin, bounds.yMin, bounds.zMin) + shift, new Vector3Int(bounds.xMax, bounds.yMax, bounds.zMax) + shift);
    }
    public static void RotateAndShiftPoint(this ref Vector3Int point, Vector3Int shift, int rotation)
    {
        point.RotatePoint(rotation);
        point = point + shift;
    }
}