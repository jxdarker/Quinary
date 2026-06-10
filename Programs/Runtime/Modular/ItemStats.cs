using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public struct ItemStats
{
    public bool NeedLocalized;
    public string StringTableName;
    public string Name;
    public List<string> Values;
    public ItemStats(string name, object Value, bool NeedLocalized = false, string StringAssetName = "ItemStats")
    {
        Name = name;
        this.NeedLocalized = NeedLocalized;
        this.Values = new() { Value?.ToString() };
        this.StringTableName = StringAssetName;
    }
    public ItemStats(string name, List<Trait> Values, bool NeedLocalized = true, string StringAssetName = "TraitName")
    {
        Name = name;
        this.NeedLocalized = NeedLocalized;
        this.Values = Values.Select(x => x.name).ToList();
        if (this.Values.Count() == 0) this.Values.Add("None");
        this.StringTableName = StringAssetName;
    }
    public ItemStats(string name, Enum Values, bool NeedLocalized = true, string StringAssetName = "ItemStats")
    {
        Name = name;
        this.NeedLocalized = NeedLocalized;
        List<string> s = new();
        foreach (Enum p in Enum.GetValues(Values.GetType()))
        {
            if (Values.HasFlag(p)) s.Add(p.ToString());
        }
        if (s.Count > 1) s.Remove("None");
        this.Values = s;
        this.StringTableName = StringAssetName;
    }
}