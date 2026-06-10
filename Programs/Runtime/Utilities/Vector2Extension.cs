using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Vector2Extension
{
    public static float VecToDeg(Vector2 vector)
    {
        float angleRadians = Mathf.Atan2(vector.y, vector.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        return angleDegrees;
    }
    public static Vector2 DegToVec(float i)
    {
        float angleRadians = i * Mathf.Deg2Rad;

        float x = Mathf.Cos(angleRadians);
        float y = Mathf.Sin(angleRadians);

        Vector2 vector = new Vector2(x, y);
        return vector;
    }
    public static Vector3 ZeroZ(this Vector2 vector)
    {
        return new Vector3(vector.x, vector.y, 0);
    }
    public static Vector3Int ZeroZ(this Vector2Int vector)
    {
        return new Vector3Int(vector.x, vector.y, 0);
    }
}
