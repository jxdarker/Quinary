using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuelFluid : FluidDefinition, IFuel
{
    [SerializeField]
    private int _durationPerFuel;
    [SerializeField]
    private int _durationPerPower;

    public int DurationPerFuel => _durationPerFuel;

    public int DurationPerPower => _durationPerPower;
}
