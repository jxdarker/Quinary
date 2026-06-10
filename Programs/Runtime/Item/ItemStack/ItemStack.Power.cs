using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class ItemStack
{
    public bool ShouldDisplayPowerBar()
    {
        return definition.ShouldDisplayPowerBar(this);
    }
    public bool ShouldDisplayFuelBar()
    {
        return definition.ShouldDisplayFuelBar(this);
    }
    public bool ShouldDisplayDamageBar()
    {
        return definition.ShouldDisplayDamageBar(this);
    }
    public bool CanUpdatePower(int amount)
    {
        var powertag = tags.GetPowerTag();
        return powertag.Power + amount <= powertag.MaxPower && powertag.Power + amount >= 0;
    }
    public void UpdatePower(int amount)
    {
        var powertag = tags.GetPowerTag();
        powertag.Power += amount;
        PlayerHUD.Instance.UpdateHand();
    }
    public void SetPower(int amount, int maxpower)
    {
        var powertag = tags.GetPowerTag();
        powertag.Power = amount;
        powertag.MaxPower = maxpower;
        PlayerHUD.Instance.UpdateHand();
    }
    public int MaxPower()
    {
        return tags.GetPowerTag().MaxPower;
    }
    public int CurrentPower()
    {
        return tags.GetPowerTag().Power;
    }
    public int MaxFluidAmount()
    {
        return definition is IHasFluid fs ? fs.GetFluidCapacity(this) : 10000;
    }
    public int CurrentFluidAmount()
    {
        return tags.GetOrCreateFluidTag().Amount;
    }
}
