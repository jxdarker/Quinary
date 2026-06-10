using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class VisionaryActionCategoryExtensions
{
    public static Type ToType(this VisionaryActionCategory category)
    {
        return category switch
        {
            VisionaryActionCategory.AutoCraft => typeof(AutoCraftVAction),
            VisionaryActionCategory.SwitchController => typeof(SwitchControllerVAction),
            VisionaryActionCategory.Robofunctor => typeof(RobofunctorVAction),
            VisionaryActionCategory.Detonate => typeof(DetonateVAction),
            VisionaryActionCategory.SendCommand => typeof(CommandVAction),
            _ => throw new System.NotImplementedException(),
        };
    }
}
