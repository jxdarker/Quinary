using System;
using UnityEngine;

[Flags]
public enum IdentifiableType
{
    None = 0,
    Metal = 1,
    PermissionKey = 2,
    Nanobot = 4
}

public static class IdentifiableTypeExtension
{
    public static Sprite GetSprite(this IdentifiableType type)
    {
        return null;
    }
    public static string GetUnlocalizedKey(this IdentifiableType type) => "Unidentified" + type.ToString();
}