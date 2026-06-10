using Sirenix.OdinInspector;
using UnityEngine;

public struct TradeLootEntry: IHasWeight
{
    [ItemStackAttribute]
    [HorizontalGroup("A")]
    public ItemStack SellItem;
    [VerticalGroup("A/B")]
    public int Weight;
    [MinMaxSlider(1, 200)]
    [VerticalGroup("A/B")]
    public Vector2Int PriceRange;
    [MinMaxSlider(1, 20)]
    [VerticalGroup("A/B")]
    public Vector2Int StockRange;
    public int GetWeight() => Weight;
}
