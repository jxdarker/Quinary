using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class AngleUtilities
{
    public static int RoundToNearest90(float angle)
    {
        int[] angles = { 0, 90, 180, 270 };
        float minDifference = float.MaxValue;
        int nearestAngle = 0;

        foreach (int targetAngle in angles)
        {
            float difference = Mathf.Abs(Mathf.DeltaAngle(angle, targetAngle));
            if (difference < minDifference)
            {
                minDifference = difference;
                nearestAngle = targetAngle;
            }
        }
        return nearestAngle;
    }
}
