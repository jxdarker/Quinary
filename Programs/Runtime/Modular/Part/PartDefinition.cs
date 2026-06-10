using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class PartDefinition : SerializedScriptableObject
{
    [PreviewField, HideLabel]
    public Sprite Icon;
    [HorizontalGroup("1")]
    public int StabilityCost;
    [HorizontalGroup("1")]
    public int MesatudeCost;
    public Dictionary<ItemDefinition, Texture2D> PartOverlays = new();
    public virtual bool IsMaterialPart => false;
    public virtual Sprite GetPartIcon(ItemDefinition item, ItemDefinition material = null) => Icon;
    public virtual Texture2D GetModularItemOverlay(ItemDefinition item, ItemDefinition material = null)
    {
        return PartOverlays[item];
    }
    public virtual string GetUnlocalizedNameKey() => name;
    public virtual string GetUnlocalizedDescKey() => name;
}