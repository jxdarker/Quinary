using UnityEngine;
using System.Linq;

public class IdentifiableItem : ItemDefinition, IIdentifiable
{
    public IdentifiableType IdentifiableType { get; set; }
    public override Sprite GetIcon(ItemStack itemStack)
    {
        return GameManager.Instance.SaveData.IdentifiedItem.Contains(this) ? GetDefaultIcon() : IdentifiableType.GetSprite();
    }

    public override string GetUnlocalizedNameKey() => GameManager.Instance.SaveData.IdentifiedItem.Contains(this) ? name : IdentifiableType.GetUnlocalizedKey();
    public override string GetUnlocalizedDescKey() => GameManager.Instance.SaveData.IdentifiedItem.Contains(this) ? name : IdentifiableType.GetUnlocalizedKey();
}
