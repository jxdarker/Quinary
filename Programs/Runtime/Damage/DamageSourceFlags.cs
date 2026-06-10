using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum DamageSourceFlags
{
    None = 0,
    Piercing = 1,
    Inevitable= 2,
    Transformed = 4
}
