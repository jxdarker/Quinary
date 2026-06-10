using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FluidTag : ItemTag
{
    public FluidDefinition Fluid;
    public int Amount; 
    public FluidTag()
    {
        this.Fluid = null;
        this.Amount = 0;
    }
    public FluidTag(FluidDefinition fluid, int Amount)
    {
        this.Fluid = fluid;
        this.Amount = Amount;
    }
}
