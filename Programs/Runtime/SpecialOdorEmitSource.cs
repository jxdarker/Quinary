using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialOdorEmitSource : OdorEmitSource
{
    public SmellableType SmellableType;
    public override OdorSource OnSmell(PlayerSense Smeller)
    {
        return Odor;
    }
    public override bool CanSmell(PlayerSense Smeller)
    {
        return Smeller.SmellableType.HasFlag(SmellableType);
    }
}