using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class FacingUtilities
{
    public static void LookAt(this GameObject looker, GameObject looked)
    {
        looker.transform.rotation = looker.GetLookQuat(looked);
    }
    public static void Rotate(this GameObject looker, float angle)
    {
        looker.transform.rotation = (looker.ObjToRotZ() + angle).RotZToQuat();
    }
    /*
     * 
     */
    public static Quaternion GetLookQuat(this GameObject looker, GameObject looked)
    {
        return Quaternion.Euler(0, 0, looker.GetLookRotZ(looked));
    }
    public static float GetLookRotZ(this GameObject looker, GameObject looked)
    {
        return Vector2Extension.VecToDeg(looker.GetLookDir(looked));
    }
    public static Vector2 GetLookDir(this GameObject looker, GameObject looked)
    {
        return looked.transform.position - looker.transform.position;
    }
    public static Quaternion DirToQuat(this Vector2 looker)
    {
        return Quaternion.Euler(0, 0, DirToRotZ(looker));
    }
    public static Vector2 QuatToDir(this Quaternion looker, float deltaAngle = 0f)
    {
        return RotZToDir(looker.eulerAngles.z + deltaAngle);
    }
    public static float QuatToRotZ(this Quaternion looker)
    {
        return looker.eulerAngles.z;
    }
    public static Vector2 ObjToDir(this GameObject looker)
    {
        return QuatToDir(looker.transform.rotation);
    }
    public static float ObjToRotZ(this GameObject looker)
    {
        return QuatToRotZ(looker.transform.rotation);
    }
    public static float DirToRotZ(this Vector2 vector)
    {
        float angleRadians = Mathf.Atan2(vector.y, vector.x);
        float angleDegrees = angleRadians * Mathf.Rad2Deg;
        return angleDegrees;
    }
    public static Vector2 RotZToDir(this float i)
    {
        float angleRadians = i * Mathf.Deg2Rad;

        float x = Mathf.Cos(angleRadians);
        float y = Mathf.Sin(angleRadians);

        Vector2 vector = new Vector2(x, y);
        return vector;
    }
    public static Quaternion RotZToQuat(this float i)
    {
        return Quaternion.Euler(0, 0, i);
    }
}
