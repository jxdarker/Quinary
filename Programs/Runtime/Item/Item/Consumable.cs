using Parts;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Consumable : ProgressItem
{
    public bool Consume;
    public int DamageChange;
    public int PowerChange;
    public int FuelChange;

    public IProvider<EffectInstance>[] EffectsProlong;
    public IProvider<EffectInstance>[] EffectsShorten;
    [AssetSelector(Paths = "Assets/Quinary/Prefab/Feedback")]
    public GameObject Feedback;

    public override void UseStart(Hand hand, ItemStack stack, GameObject player)
    {
        if (hand == Hand.OffHand)
        {
            if (Feedback) Instantiate(Feedback, player.transform.position, Quaternion.identity);
            player.GetComponent<ActionEntity>().TryStartProgressAction(ProgressTime, () => OnProgressEnd(hand, stack, player), true, true);
        }
    }

    public override void OnProgressEnd(Hand hand, ItemStack stack, GameObject player)
    {
        player.GetComponent<PlayerStatus>().UpdateHealth(DamageChange);
        player.GetComponent<PlayerStatus>().UpdatePower(PowerChange);
        player.GetComponent<PlayerStatus>().UpdateFuel(FuelChange);

        foreach (var v in EffectsProlong)
        {
            player.GetComponent<EffectableEntity>().ProlongEffect(v.Get());
        }
        foreach (var v in EffectsShorten)
        {
            player.GetComponent<EffectableEntity>().ShortenEffect(v.Get());
        }
        if (Consume)
        {
            player.GetComponent<PlayerInventory>().ConsumeHoldingItem(hand, 1);
        }
    }
}
