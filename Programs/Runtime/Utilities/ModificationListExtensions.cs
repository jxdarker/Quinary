using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class ModificationListExtensions
{
    public static T GetModifaction<T>(this List<Modification> modifications) where T : Modification
    {
        return modifications.OfType<T>().FirstOrDefault();
    }
}
