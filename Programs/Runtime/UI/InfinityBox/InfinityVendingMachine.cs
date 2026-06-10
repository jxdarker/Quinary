using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using MoreMountains.Tools;
public class InfinityVendingMachine : BaseUI
{
    public Transform ItemStockList;
    public GameObject ItemStock;
    public ItemCategory nowcategory = ItemCategory.Part;
    public void Start()
    {
        UpdateDisplayItemsCreator();
    }
    public void UpdateDisplayItemsCreator()
    {
        ItemStockList.MMDestroyAllChildren();
        var list = Addressables.LoadAssetsAsync<ItemDefinition>("Item", def => {
            if (def.Category.HasFlag(nowcategory))
            {
                var go = Instantiate(ItemStock, ItemStockList);
                go.GetComponent<InfinityItemStock>().definition = def;
                go.GetComponent<InfinityItemStock>().ui = this;
                go.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = def.GetDefaultIcon();
            }
        }).WaitForCompletion();
    }
    public void SetCategoryFilter(ItemCategory category)
    {
        nowcategory = category;
        UpdateDisplayItemsCreator();
    }
}
