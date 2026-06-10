using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MartialArtsModification : Modification
{
    public DamageSource AdditionDamage;
    public IProvider<EffectInstance> SwingAdditionEffect;
    public int AdditionBlockAccumulator;
}
