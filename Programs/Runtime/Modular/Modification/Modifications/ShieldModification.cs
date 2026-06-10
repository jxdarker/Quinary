using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldModification : Modification
{
    public DamageSource BashAdditionDamage;
    public IProvider<EffectInstance> BashAdditionEffect;
    public bool RemoveBlindSpot;
}
