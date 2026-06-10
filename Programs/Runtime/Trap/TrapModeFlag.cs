using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum TrapModeFlag
{
    DetonateByPlayer = 1,
    DetonateByEntity= 2,
    DetonateByFacility = 4,
}
