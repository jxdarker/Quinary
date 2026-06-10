using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSource
{
    public DamageType type;
    public int amount;
    public DamageSourceFlags Flags;
    public DamageSource(DamageType type, int amount, DamageSourceFlags Flags = DamageSourceFlags.None)
    {
        this.type = type;
        this.amount = amount;
        this.Flags = Flags;
    }
    public override string ToString()
    {
        return type.ToString() + "/" + amount.ToString();
    }
}
