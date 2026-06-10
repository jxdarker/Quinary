using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasFluid
{
    public FluidDefinition GetCurrentFluid(ItemStack stack);
    public int GetCurrentFluidAmount(ItemStack stack);
    public int GetFluidCapacity(ItemStack stack);
    public bool CanStackTo(ItemStack item, ItemStack target)
    {
        return target.definition is IHasFluid ifs && target.definition is IHasFluid tfs && (tfs.GetCurrentFluidAmount(target) == 0 || (ifs.GetCurrentFluid(item).name == tfs.GetCurrentFluid(item).name)); //因為Addressables裡的Reference和直接給的Reference有可能不一樣
    }
    public void TryStackTo(ItemStack item, ItemStack target)
    {
        if (item.definition is IHasFluid ifs && target.definition is IHasFluid tfs)
        {
            var total = ifs.GetCurrentFluidAmount(item) + tfs.GetCurrentFluidAmount(target);
            var tmax = tfs.GetFluidCapacity(target);
            var ift = item.tags.GetOrCreateFluidTag();
            var tft = target.tags.GetOrCreateFluidTag();
            if (total > tmax)
            {
                var transportAmount = tmax - tft.Amount;
                AddFluid(target, ift.Fluid, transportAmount);
                ConsumeFluid(item, transportAmount);
            }
            else
            {
                var transportAmount = ift.Amount;
                AddFluid(target, ift.Fluid, transportAmount);
                ConsumeFluid(item, transportAmount);
            }
        }
    }
    public bool CanConsume(ItemStack item, int amount)
    {
        if (item.definition is IHasFluid ifs)
        {
            return ifs.GetCurrentFluidAmount(item) >= amount;
        }
        return false;
    }
    public void ConsumeFluid(ItemStack item, int amount)
    {
        if (item.definition is IHasFluid ifs)
        {
            var currentAmount = ifs.GetCurrentFluidAmount(item);
            var ift = item.tags.GetOrCreateFluidTag();

            ift.Amount = currentAmount - amount;
            if (ift.Amount <= 0) ift.Fluid = null;
        }
    }
    public bool CanAdd(ItemStack item, FluidDefinition fluid, int amount)
    {
        if (item.definition is IHasFluid ifs)
        {
            return ifs.GetFluidCapacity(item) >= amount + ifs.GetCurrentFluidAmount(item);
        }
        return false;
    }
    public void AddFluid(ItemStack item, FluidDefinition fluid, int amount)
    {
        if (item.definition is IHasFluid ifs)
        {
            var currentAmount = ifs.GetCurrentFluidAmount(item);
            var ift = item.tags.GetOrCreateFluidTag();

            ift.Amount = currentAmount + amount;
            ift.Fluid = fluid;
        }
    }
}
