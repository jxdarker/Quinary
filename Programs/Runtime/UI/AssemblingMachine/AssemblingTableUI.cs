using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class AssemblingTableUI : BaseUI
{
    public Transform RecipeListUI;
    public AbstractAssemblingRecipe SelectedRecipe;
    public GameObject craft;
    public Transform Inputs;
    public Transform Outputs;

    public bool InfinityMode;
    public bool FullInventory;

    public MMF_Player ClickFeedback;
    public MMF_Player CraftFeedback;

    public ItemStorage InputStorage;
    public ItemStorage OutputStorage;
    public FullPlayerInventoryUI FullPlayerInventory;
    private ICraftStation CraftStation => FullPlayerInventory ? FullPlayerInventory : Facility.GetComponent<StorageFacility>();
    public void Start()
    {
        if (!FullInventory) InputStorage = Facility.GetComponent<StorageFacility>().storage[0];
        Inputs.GetComponent<ItemStorageUI>().SetStorage(InputStorage);
        if (!FullInventory) OutputStorage = Facility.GetComponent<StorageFacility>().storage[1];
        Outputs.GetComponent<ItemStorageUI>().SetStorage(OutputStorage);

        InputStorage.OnStorageChange += UpdateCraftButton;

        UpdateRecipeList();
    }
    public void OnDestroy()
    {
        InputStorage.OnStorageChange -= UpdateCraftButton;
    }
    public void UpdateRecipeList()
    {
        var list = Addressables.LoadAssetsAsync<AbstractAssemblingRecipe>("AssemblingRecipe", x => { }).WaitForCompletion();
        var prefab = Addressables.LoadAssetAsync<GameObject>("UI/Recipe").WaitForCompletion();
        foreach (var def in list)
        {
            if (FullInventory && def.IsValid(CraftStation, gameObject)) continue;
            var b = Instantiate(prefab, RecipeListUI);
            b.GetComponent<AssemblingRecipeUI>().InitialRecipeDisplay(def);
        }
    }
    public void Craft()
    {
        if (SelectedRecipe != null) SelectedRecipe.Craft(CraftStation, gameObject, InfinityMode);
        CraftFeedback.PlayFeedbacks();
        UpdateCraftButton();
    }
    public void UpdateCraftButton()
    {
        craft.SetActive(SelectedRecipe != null && SelectedRecipe.Match(CraftStation, gameObject, InfinityMode));
    }
    /*
     * ¼s¼½
     */
    public void OnClickRecipe(RecipeDefinition recipe)
    {
        if (recipe is AbstractAssemblingRecipe abstractAssemblingRecipe)
        {
            SelectedRecipe = abstractAssemblingRecipe;

        }
        ClickFeedback.PlayFeedbacks();
        UpdateCraftButton();
    }
}
