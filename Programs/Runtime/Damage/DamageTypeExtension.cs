using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DamageTypeExtension
{
    public static Color GetColor(this DamageType type)
    {
        return type switch
        {
            DamageType.Radiation => Color.blue,
            DamageType.Projectile => Color.yellow,
            DamageType.Explosion => Color.red,
            DamageType.Sharp => new Color(1, 1, 0.5f, 1),
            DamageType.Blunt => new Color(0.75f, 1, 1, 1),
            DamageType.Corrosion => Color.green,
            DamageType.Electric => Color.cyan,
            DamageType.Magnetic => Color.gray,
            DamageType.Temperature => new Color(1, 0.5f, 0, 1),
            DamageType.Distort => new Color(0.5f, 0, 1, 1)
        };
    }
    public static bool IsPhysicsDamage(this DamageType type)
    {
        return type is DamageType.Sharp or DamageType.Blunt or DamageType.Projectile or DamageType.Explosion;
    }
}