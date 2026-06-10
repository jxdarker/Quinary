using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwingableModification : Modification
{
    public DamageSource AdditionDamage;
    public IProvider<EffectInstance> SwingAdditionEffect;
    public int AdditionBlockAccumulator;
    public bool PiercingDamage;
}
