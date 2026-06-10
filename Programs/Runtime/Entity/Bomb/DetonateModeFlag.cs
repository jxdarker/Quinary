using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum DetonateModeFlag
{
    DetonateOnCountdownFinish = 1,
    DetonateOnTouchEntity = 2,
    DetonateOnTouchWall = 4,
    ManualDetonate = 8,
    DetonateOnTouchProjectile = 16
}