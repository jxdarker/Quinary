using ItemLabels;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class ItemLabel
{

}

public static class ItemLabelListExtension
{
    public static IEnumerable<T> GetLabels<T>(this List<ItemLabel> labels) where T : ItemLabel => labels.OfType<T>();
    public static MaterialLabel GetMaterialLabel(this List<ItemLabel> labels) => labels.OfType<MaterialLabel>().FirstOrDefault();
}