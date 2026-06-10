using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum VisibleType
{
    None = 0,
    Visible = 1,
    Infrared = 2,
    Ultraviolet = 4,
    Soul = 8
}
