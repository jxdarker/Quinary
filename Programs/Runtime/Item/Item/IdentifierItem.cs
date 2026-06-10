using UnityEngine;
using System.Collections.Generic;

public class IdentifierItem : ItemDefinition, ICanInteract
{
    public IdentifiableType Type;
    public bool CanInteractWith(ItemStack item, ItemStack target, GameObject user)
    {
        return target.definition is IIdentifiable identifiable && Type == identifiable.IdentifiableType;
    }

    public void InteractWith(ItemStack item, ItemStack target, GameObject user)
    {
        GameManager.Instance.SaveData.AddNewIdentifiedItem(target.definition as IIdentifiable);
        ItemStack.Cost(ref item, 1);
    }
}
