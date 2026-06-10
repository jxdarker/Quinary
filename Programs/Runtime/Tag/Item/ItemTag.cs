using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public abstract class ItemTag
{

}
public static class ItemTagListExtension
{
    public static bool HasTag<T>(this List<ItemTag> tags) where T : ItemTag => tags.OfType<T>().Count() != 0;
    public static T GetTag<T>(this List<ItemTag> tags) where T : ItemTag => tags.OfType<T>().FirstOrDefault();
    public static T GetOrCreateTag<T>(this List<ItemTag> tags) where T : ItemTag, new()
    {
        var get = tags.GetTag<T>();
        if (get == null)
        {
            var create = new T();
            tags.Add(create);
            return create;
        }
        else
        {
            return get;
        }
    }
    public static IEnumerable<T> GetTags<T>(this List<ItemTag> tags) where T : ItemTag => tags.OfType<T>();
    public static PartTag GetPartTag<T>(this List<ItemTag> tags) where T : PartDefinition => tags.OfType<PartTag>().Where(x => x.definition is T).FirstOrDefault();
    public static PartTag GetPartTag(this List<ItemTag> tags, Type type) => tags.OfType<PartTag>().Where(x => type?.IsAssignableFrom(x?.definition.GetType()) ?? false).FirstOrDefault();
    public static IEnumerable<PartTag> GetPartTags(this List<ItemTag> tags) => tags.OfType<PartTag>();
    public static ChipTag GetChipTag(this List<ItemTag> tags) => tags.OfType<ChipTag>().FirstOrDefault();
    public static PowerTag GetPowerTag(this List<ItemTag> tags) => GetOrCreateTag<PowerTag>(tags);
    public static FluidTag GetOrCreateFluidTag(this List<ItemTag> tags) => tags.GetOrCreateTag<FluidTag>();
    public static FluidTag GetFluidTag(this List<ItemTag> tags) => tags.GetTag<FluidTag>();
    public static AmmoTag GetAmmoTag(this List<ItemTag> tags) => tags.GetOrCreateTag<AmmoTag>();
    public static CooldownTag GetCooldownTag(this List<ItemTag> tags) => tags.GetTag<CooldownTag>();
    public static DurabilityTag GetDurabilityTag(this List<ItemTag> tags) => tags.GetOrCreateTag<DurabilityTag>();
}