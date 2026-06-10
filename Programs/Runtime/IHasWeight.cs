using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public interface IHasWeight
{
    public int GetWeight();
    public static int CalculateTotalWeight<T>(IEnumerable<T> ihw) where T : IHasWeight => ihw.Sum(x => x.GetWeight());
    public static int CalculateIndexOfNearestWeight<T>(List<T> ihw, int currentweight) where T : IHasWeight
    {
        int AccumulateWeight = 0;
        int index = 0;
        foreach (var entry in ihw)
        {
            AccumulateWeight += entry.GetWeight();
            if (AccumulateWeight > currentweight) break;
            index++;
        }
        return index;
    }
}
