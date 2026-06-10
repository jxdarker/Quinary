using Parts;
using System;
using System.Collections.Generic;

public class Head : Equipment
{
    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(NeuralNetwork), //負責最大改裝上限
            1 => typeof(ImageSensor), //Eye
            2 => typeof(ChemicalSensor), //Nose
            3 => typeof(SoundSensor), //Ear
            _ => null
        };
    }
    public Sector GetSector(ItemStack itemStack)
    {
        return itemStack.GetPartDefinition<ImageSensor>().VisionSector;
    }
    public VisibleType GetVisibleObject(ItemStack itemStack)
    {
        return itemStack.GetPartDefinition<ImageSensor>().VisibleObject;
    }
    public int GetOlfactorySensitivity(ItemStack itemStack)
    {
        return itemStack.GetPartDefinition<ChemicalSensor>().OlfactorySensitivity;
    }
    public override IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        yield return new("VisibleAngle", GetSector(stack).Radius);
        yield return new ("VisibleRadius", GetSector(stack).Angle);
        yield return new ("VisibleObject", GetVisibleObject(stack));
        yield return new ("OlfactorySensitivity", GetOlfactorySensitivity(stack));
    }

    public override RepairType GetRepairableType() => RepairType.Cleanse;
}
