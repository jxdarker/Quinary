using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatternChip : ItemDefinition, IEquipment
{
    public EquipmentType EquipmentType { get => EquipmentType.PatternChip; }

    public bool Rewritable;
    public int Size;
    public float FaultChance;
    public int MaxDissipationPressure;

    public ChipTag GetBoard(ItemStack stack)
    {
        var v = stack.tags.GetChipTag();
        if (v == null)
        {
            v = new ChipTag();
            stack.tags.Add(v);
        }
        return v;
    }
}
