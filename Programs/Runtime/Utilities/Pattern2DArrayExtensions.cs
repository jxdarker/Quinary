using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Pattern2DArrayExtensions
{
    public static ref Pattern GetPattern(this Pattern[,] Patterns, Vector2Int v)
    {
        return ref Patterns[v.x, v.y];
    }
    public static ref Pattern GetPatternOnPort(this Pattern[,] Patterns, Vector2Int originPos, PortEnum port)
    {
        return ref Patterns.GetPattern(originPos.ApplyOn(port));
    }
    public static Vector2Int FindPosition(this Pattern[,] Patterns, Pattern pattern)
    {
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (Patterns[i, j] == pattern)
                {
                    return new Vector2Int(i, j);
                }
            }
        }
        return new Vector2Int(-1, -1);
    }
    public static IEnumerable<PatternInfo> Find(this Pattern[,] Patterns, Func<Pattern, bool> func)
    {
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (Patterns[i, j] != null && func(Patterns[i, j])) yield return new(Patterns[i, j], new Vector2Int(i, j));
            }
        }
    }
    public static IEnumerable<PatternInfo> FindType<T>(this Pattern[,] Patterns) where T : PatternDefinition
    {
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (Patterns[i, j] != null && Patterns[i, j].Definition is T) yield return new (Patterns[i, j], new Vector2Int(i, j));
            }
        }
    }
    public static IEnumerable<PatternInfo> FindType<T>(this Pattern[,] Patterns, Func<Pattern, bool> func) where T : PatternDefinition
    {
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (func(Patterns[i, j])) yield return new(Patterns[i, j], new Vector2Int(i, j));
            }
        }
    }
    public static bool Contains(this Pattern[,] Patterns, Pattern pattern)
    {
        return Patterns.FindPosition(pattern) != new Vector2Int(-1, -1);
    }
}
