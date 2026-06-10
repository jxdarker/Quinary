using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public static class PatternConfigDictionaryExtensions
{
    public static T Get<T>(this Dictionary<string, PatternConfig> dict, string Name) where T : PatternConfig
    {
        if (dict.TryGetValue(Name, out var config))
        {
            return config as T;
        }
        return null;
    }
}