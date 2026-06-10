using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Sector
{
    public float Radius;
    public float Angle;
    public Sector(float radius, float angle)
    {
        Radius = radius;
        Angle = angle;
    }
    public override string ToString()
    {
        return Radius.ToString() + ", " + Angle.ToString() + "¢X";
    }
}
