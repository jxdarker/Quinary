using ItemLabels;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ItemDefinition : SerializedScriptableObject
{
    public ItemCategory Category;
    public ItemContainerFilterType FilterType;

    [SerializeField,PreviewField,HideLabel,HorizontalGroup("A",0.2f)]
	private Sprite Icon;
	public int MaxStackSize = 1;
    public List<ItemLabel> ItemLabels = new();

    [Range(0, 100)]
    public int MarketPrice = 0;// 0 UnSellable
	public void Drop()
	{

	}
	public virtual bool TwoHanded() => false;

	public virtual ItemStorage GetItemStorage(ItemStack stack)
	{
		return null;
	}
    public virtual Sprite GetIcon(ItemStack itemStack)
    {
        return GetDefaultIcon();
    }
    public Sprite GetDefaultIcon()
    {
        return Icon;
    }
    public virtual Material GetRenderMaterial(ItemStack itemStack)
    {
        return null;
    }
    public virtual bool ShouldDisplayPowerBar(ItemStack stack)
    {
        return false;
    }
    public virtual bool ShouldDisplayDamageBar(ItemStack stack)
    {
        return false;
    }
    public virtual bool ShouldDisplayFuelBar(ItemStack stack)
    {
        return false;
    }
    public virtual int GetMaxDurability(ItemStack stack)
    {
        return 1;
    }
    public virtual float HoldingSpeedModifier(ItemStack stack) => 0;
    public virtual string GetUnlocalizedNameKey() => name;
    public virtual string GetUnlocalizedDescKey() => name;
    public virtual IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
    {
        var materialalabel = ItemLabels.GetMaterialLabel();
        if (materialalabel != null)
        {
            yield return new("Hardness", materialalabel.Hardness);
            yield return new("Toughness", materialalabel.Toughness);
            yield return new("Density", materialalabel.Density);
            yield return new("Stability", materialalabel.Stability);
            yield return new("Mesatude", materialalabel.Mesatude);
            yield return new("Traits", materialalabel.Traits);
        }
    }
    /*
	 * ³q¥Î¨ç¼Æ
	 */
    /*
     * Get
     */
    public static ItemDefinition Get(string name)
    {
        return Addressables.LoadAssetAsync<ItemDefinition>("Item/" + name).WaitForCompletion();
    }
    public static bool operator ==(ItemDefinition a, ItemDefinition b)
    {
        return a?.name == b?.name;
    }
    public static bool operator !=(ItemDefinition a, ItemDefinition b)
    {
        return !(a == b);
    }
}