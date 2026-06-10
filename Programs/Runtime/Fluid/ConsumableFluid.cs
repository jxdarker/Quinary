using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsumableFluid : FluidDefinition
{
    public int ConsumeTimePerLiter;

    public int HealthChangePerFluid;
    public int PowerChangePerFluid;
    public int FuelChangePerFluid;

    public List<EffectInstance> ConsumeProlongEffects = new();
    public List<EffectInstance> ConsumeShortenEffects = new();
    public void OnProgressEnd(Hand hand, ItemStack stack, GameObject player, ConsumableFluid cf)
    {
        player.GetComponent<PlayerStatus>().UpdateHealth(cf.HealthChangePerFluid);
        player.GetComponent<PlayerStatus>().UpdatePower(cf.PowerChangePerFluid);
        player.GetComponent<PlayerStatus>().UpdateFuel(cf.FuelChangePerFluid);

        foreach (var v in cf.ConsumeProlongEffects)
        {
            player.GetComponent<EffectableEntity>().ProlongEffect(v);
        }
        foreach (var v in cf.ConsumeShortenEffects)
        {
            player.GetComponent<EffectableEntity>().ShortenEffect(v);
        }
        player.GetComponent<PlayerInventory>().ConsumeHoldingItem(hand, 1);
    }
}
