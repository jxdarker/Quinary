using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerTag : ItemTag
{
    public int MaxPower;
    public int Power;
    public PowerTag()
    {
        this.MaxPower = 0;
        this.Power = 0;
    }
    public PowerTag(int MaxPower, int Power)
    {
        this.MaxPower = MaxPower;
        this.Power = Power;
    }
}
