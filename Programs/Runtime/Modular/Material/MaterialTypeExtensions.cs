using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public static class MaterialTypeExtensions
{
    public static Sprite GetIcon(this MaterialType type)
    {
        return Addressables.LoadAssetAsync<Sprite>($"Material[{type}]").WaitForCompletion();
    }
    public static IEnumerable<Sprite> GetIcons(this MaterialType type)
    {
        foreach (MaterialType flag in Enum.GetValues(typeof(MaterialType)))
        {
            if (type.HasFlag(flag))
            {
                yield return GetIcon(flag);
            }
        }
    }
}
