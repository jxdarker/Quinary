using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Parts;

public class Body : Equipment
{
    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(ArmorPlate),
            1 => typeof(PowerCell),
            2 => typeof(BatteryBox),
            3 => typeof(FuelTank),
            _ => null
        };
    }
    public int GetDefenseValue(ItemStack itemStack, DamageType type)
    {
        int value = 0;
        //物理提供
        if (type.IsPhysicsDamage())
        {
            value += itemStack.tags.GetPartTag<ArmorPlate>().material.Hardness / 3;
        }
        //Trait提供
        foreach (var i in itemStack.tags.GetPartTag<ArmorPlate>().material.Traits)
        {
            if (i is DefenseStatesTrait trait)
            {
                value += trait.AdditionDefenseStats.Defense.TryGetValue(type, out int output) ? output : 0;
            }
        }
        //Modification提供
        foreach (var j in itemStack.tags.GetPartTag<ArmorPlate>().modifications)
        {
            if (j is DefenseStatesModification modification)
            {
                value += modification.AdditionDefenseStats.Defense.TryGetValue(type, out int output) ? output : 0;
            }
        }
        return value;
    }
    public (DamageType to, int max) GetTransformValue(ItemStack itemStack, DamageType type)
    {
        //Trait提供
        foreach (var i in itemStack.tags.GetPartTag<ArmorPlate>().material.Traits)
        {
            if (i is DefenseStatesTrait trait)
            {
                if (trait.AdditionDefenseStats.Transform.TryGetValue(type, out var result)) return result;
            }
        }
        //Modification提供
        foreach (var j in itemStack.tags.GetPartTag<ArmorPlate>().modifications)
        {
            if (j is DefenseStatesModification modification)
            {
                if(modification.AdditionDefenseStats.Transform.TryGetValue(type, out var result)) return result;
            }
        }
        return (type, 0);
    }
    public int GetMaxPower(ItemStack stack)
    {
        return stack.GetPartDefinition<BatteryBox>().PowerCapacity;
    }
    public int GetMaxFuel(ItemStack stack)
    {
        return stack.GetPartDefinition<FuelTank>().FuelCapacity;
    }
    public float GetFuelConsumeRate(ItemStack stack)
    {
        return stack.GetPartDefinition<PowerCell>().FuelConsumeRate;
    }
    public float GetPowerGenerateRate(ItemStack stack)
    {
        return stack.GetPartDefinition<PowerCell>().PowerGenerateRate;
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack)
    {
        (int sta, int mes) = IModular.DefaultStabilityAndMesatude(stack);
        var platetag = stack.tags.GetPartTag<ArmorPlate>();
        return (sta + platetag.material.Stability + 1, mes + platetag.material.Mesatude);
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new ItemStats("MaxDamage", 100.ToString());
        yield return new ItemStats("MaxPower", GetMaxPower(stack).ToString());
        yield return new ItemStats("MaxFuel", GetMaxFuel(stack).ToString());
        yield return new ItemStats("FuelConsumeRate", GetFuelConsumeRate(stack).ToString());
        yield return new ItemStats("PowerGenerateRate", GetPowerGenerateRate(stack).ToString());

        foreach (DamageType t in Enum.GetValues(typeof(DamageType)))
        {
            var value = GetDefenseValue(stack, t);
            if (value != 0) yield return new ItemStats(t.ToString() + "Defense", value.ToString());
        }
    }
    public override RepairType GetRepairableType() => RepairType.Putty;
}
