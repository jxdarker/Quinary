using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct DefenseStats
{
    public Dictionary<DamageType, int> Defense;
    public Dictionary<DamageType, (DamageType to, int max)> Transform;
    public Dictionary<DamageType, float> Evasion; //°{Á×¾÷²v
}
