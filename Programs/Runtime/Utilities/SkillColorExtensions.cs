using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SkillColorExtensions
{
    public static Effect GetEffect(this SkillColor color)
    {
        return Effect.GetEffect($"{color}SkillCooldown");
    }
}
