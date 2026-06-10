using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using ItemTags;

public partial class ItemStack
{
    public List<ItemTag> tags;
    public void ApplyOnAttackTrait(GameObject assaulter, GameObject victim)
    {
        foreach(var trait in tags.OfType<TraitTag>().Select(x => x.Trait).OfType<IOnAttack>())
        {
            trait.OnAttack(assaulter, victim);
        }
    }
    public bool isOnCooldown()
    {
        return tags.HasTag<CooldownTag>();
    }
}
