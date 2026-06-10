using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FluidDefinition : ItemDefinition, IQuickSlotUsable
{
    public Tile Tile;
    public List<EffectInstance> PouredProlongEffects = new();
    public List<EffectInstance> PouredShortenEffects = new();
    
    public virtual void UseStart(Hand hand, ItemStack stack, GameObject player)//左手喝下 右手倒在腳下 要丟出去要用玻璃瓶換Mode
    {
        if (hand == Hand.OffHand)
        {
            if (stack.definition is ConsumableFluid cf)
            {
                player.GetComponent<ActionEntity>().TryStartProgressAction(cf.ConsumeTimePerLiter, () => cf.OnProgressEnd(hand, stack, player, cf), true, true);
            }
        }
    }
    public virtual void OnPoured(GameObject drenchable)
    {
        var effectable = drenchable.GetComponent<EffectableEntity>();
        if (effectable != null)
        {
            foreach (var eff in PouredProlongEffects)
            {
                effectable.ProlongEffect(eff);
            }
            foreach (var eff in PouredShortenEffects)
            {
                effectable.ShortenEffect(eff);
            }
        }
    }
}
