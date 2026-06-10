using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Linq;
using UnityEngine.UI;
using MoreMountains.Tools;
using MoreMountains.Feedbacks;
using ItemTags;

public class LatheUI : BaseUI
{

    public PartUI PartUI;
    public GameObject craft;

    public PartRecipe PartRecipe;
    public ModularItemRecipe ModularItemRecipe;

    public Transform RecipeList;
    public GameObject RecipeElement;

    public bool InfinityMode;
    public bool FullInventory;

    public MMF_Player CantExitFeedback;

    public ItemStorage ItemStorage;
    public ItemStorage InputStorage;
    public FullPlayerInventoryUI FullPlayerInventory;
    private ICraftStation CraftStation => FullPlayerInventory ? FullPlayerInventory : Facility.GetComponent<StorageFacility>();
    protected virtual void Start()
    {
        if (!FullInventory) ItemStorage = Facility.GetComponent<StorageFacility>().storage[0];
        transform.Find("Item").GetComponent<ItemStorageUI>().SetStorage(ItemStorage);
        if (!FullInventory) InputStorage = Facility.GetComponent<StorageFacility>().storage[1];
        transform.Find("Input").GetComponent<ItemStorageUI>().SetStorage(InputStorage);

        ItemStorage.OnStorageChange += ItemChange;
        InputStorage.OnStorageChange += IngredientChange;

        PartUI.UpdatePartsDisplay(ItemStorage.Items[0, 0]);

    }
    protected virtual void OnDestroy()
    {
        ItemStorage.OnStorageChange -= ItemChange;
        InputStorage.OnStorageChange -= IngredientChange;
    }
    public void ItemChange()
    {
        if (ItemStorage.Items[0, 0] != null) GameManager.Instance.OpeningGui.BroadcastMessage("OnItemChange", ItemStorage.Items[0, 0]);
        else GameManager.Instance.OpeningGui.BroadcastMessage("OnItemChangeEmpty");
        UpdateCraftButton();
    }
    public void IngredientChange()
    {
        UpdateCraftButton();
    }
    public void UpdateCraftButton()
    {
        craft.SetActive(PartRecipe != null && PartRecipe.Match(CraftStation, gameObject, InfinityMode));
    }
    /*
     * «ö¶s
     */
    public void Craft()
    {
        if (PartRecipe != null) PartRecipe.Craft(CraftStation, gameObject, InfinityMode);
        ItemChange();
    }
    public void UpdatePartRecipeList()
    {
        UpdatePartRecipeList(PartUI.NowFocusPart.type);
    } 
    public void UpdatePartRecipeList(Type type)
    {
        RecipeList.MMDestroyAllChildren();
        if (ItemStorage.Items[0, 0] == null) return;
        var list = Addressables.LoadAssetsAsync<PartRecipe>("PartRecipe", def => { }).WaitForCompletion();
        foreach (var def in list.Where(x => x.type == type && (x.specificItem == null || x.specificItem.name == ItemStorage.Items[0, 0].definition.name)))
        {
            var go = Instantiate(RecipeElement, RecipeList);
            go.GetComponent<LatheRecipeUI>().InitialRecipeDisplay(def);
        }
    }
    /*
     * ¼s¼½
     */
    public void OnClickRecipe(RecipeDefinition recipe)
    {
        if (recipe is PartRecipe partRecipe)
        {
            PartRecipe = partRecipe;
        }
        UpdateCraftButton();
    }
    public void OnClickPart((Type definition, PartTag part) args)
    {
        UpdatePartRecipeList(args.definition);
        UpdateCraftButton();
    }
}
