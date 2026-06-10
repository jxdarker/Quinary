using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
public class DroneEntity : ControllableEntity
{
    public override void OnBeginControl()
    {
        PlayerHUD.Instance.DisableHUD();
    }
    public override void OnEndControl()
    {
        PlayerHUD.Instance.EnableHUD();
    }
}
