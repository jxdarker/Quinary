using ItemLabels;
using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class ItemStack
{
    /*
     * Definition
     */
    public bool HasPart(Type type) => tags.GetPartTag(type) != null;
    public T GetPartDefinition<T>() where T : PartDefinition => tags.OfType<PartTag>().Select(x => x.definition).OfType<T>().FirstOrDefault();
    public PartDefinition GetPartDefinition(Type type) => tags.OfType<PartTag>().Where(x => type.IsAssignableFrom(x.definition.GetType())).Select(x => x.definition).FirstOrDefault();
    public int GetDurability()
    {
        return tags.OfType<DurabilityTag>().FirstOrDefault()?.Durability ?? 1;
    }
    public void UpdateDurability(int amount)
    {
        var tag = tags.OfType<DurabilityTag>().FirstOrDefault();
        if (tag != null)
        {
            tag = new DurabilityTag();
            tags.Add(tag);
        }
        tag.Durability += amount;
        var max = definition.GetMaxDurability(this);
        if (tag.Durability < 0) tag.Durability = 0;
        if (tag.Durability > max) tag.Durability = max;
    }
    public float GetDurabilityPercentage()
    {
        var dt = tags.OfType<DurabilityTag>().FirstOrDefault();
        if (dt != null) return dt.Durability / definition.GetMaxDurability(this);
        else return float.MaxValue;
    }
    public float GetAbilityDeminishRatio(){
        var k = GetDurabilityPercentage();
        return k switch
        {
            > 0.25f => 0,
            > 0 => 1 - k * 4,
            _ => 1,
        };
    }
    /*
     * Material
     */
    public ItemDefinition GetPartMaterialItem<T>() where T : PartDefinition =>
    tags.OfType<PartTag>()
        .Where(x => x != null &&
                    x.definition != null &&
                    typeof(T).IsAssignableFrom(x.definition.GetType()) &&
                    x.materialDefinition != null)
        .Select(x => x.materialDefinition)
        .FirstOrDefault();
    public MaterialLabel GetPartMaterialLabel<T>() where T : PartDefinition =>
    tags.OfType<PartTag>()
        .Where(x => x != null &&
                    x.definition != null &&
                    typeof(T).IsAssignableFrom(x.definition.GetType()) &&
                    x.material != null)
        .Select(x => x.material)
        .FirstOrDefault();
}
