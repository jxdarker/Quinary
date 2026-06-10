using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum MaterialType {
    Special = 0,
    Metal = 1,
    Fiber = 2,
    Rock = 4,
    Crystal = 8,
    Polymer = 16
}