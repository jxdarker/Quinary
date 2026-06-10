using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Parts;
using UnityEngine.Tilemaps;

public class Legs : Equipment
{
    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(ArtificialMuscle),
            1 => typeof(Skeleton),
            2 => typeof(FeetMorph),
            _ => null
        };
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var casingdef = stack.tags.GetPartTag<Skeleton>();
        return (sta + casingdef.material.Stability, mes + casingdef.material.Mesatude);
    }
    public float GetBaseSpeed(ItemStack stack)
    {
        var density = (stack.GetPartMaterialLabel<Skeleton>().Density - 5) * 1.5f;
        return 40f - density;
    }
    public FeetMorph GetMorph(ItemStack stack)
    {
        return stack.GetPartDefinition<FeetMorph>();
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("Agility", stack.GetPartDefinition<ArtificialMuscle>().Agility);
        var morph = GetMorph(stack);
        if (morph) yield return new ItemStats("Morph", GetMorph(stack), true, "PartName");
        else yield return new ItemStats("Morph", "None", true);
    }
    public override RepairType GetRepairableType() => RepairType.Lubricate;
}
