using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IFuel
{
    public int DurationPerFuel { get;} //消耗 1 mb 燃料需幾 tick
    public int DurationPerPower { get; } //提供 1 power 需幾 tick
}
