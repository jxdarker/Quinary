using UnityEngine;

public enum DamageResult
{
    Hit,
    Dodged,
    Blocked
}

public static class DamageResultExtensions
{
    public static bool IsImpact(this DamageResult result)
    {
        return result is DamageResult.Hit or DamageResult.Blocked;
    }
}