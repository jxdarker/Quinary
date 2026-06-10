using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class ArcFurnaceUI : BaseUI
{
    public Transform RecipeListUI;
    public SmeltingRecipe SelectedRecipe;
    public GameObject craft;
    public Transform Inputs;
    public Transform Outputs;

    public MMF_Player ClickFeedback;
    public MMF_Player CraftFeedback;

    public ItemStorage InputStorage;
    public ItemStorage OutputStorage;

    public Image Bar;
    public GameObject CraftingMask;
    private ICraftStation CraftStation => Facility.GetComponent<StorageFacility>();
    public void Start()
    {
        InputStorage = Facility.GetComponent<StorageFacility>().storage[0];
        Inputs.GetComponent<ItemStorageUI>().SetStorage(InputStorage);
        OutputStorage = Facility.GetComponent<StorageFacility>().storage[1];
        Outputs.GetComponent<ItemStorageUI>().SetStorage(OutputStorage);

        InputStorage.OnStorageChange += UpdateCraftButton;

        Facility.GetComponent<ArcFurnace>().OnSmeltingDone += OnSmeltingDone;
        Facility.GetComponent<ArcFurnace>().OnSmeltingTick += OnSmeltingTick;
        if (!Facility.GetComponent<ArcFurnace>().CanEditInputOutput()) CraftingMask.SetActive(true);
        UpdateRecipeList();
    }
    public void OnDestroy()
    {
        InputStorage.OnStorageChange -= UpdateCraftButton;
        Facility.GetComponent<ArcFurnace>().OnSmeltingDone -= OnSmeltingDone;
        Facility.GetComponent<ArcFurnace>().OnSmeltingTick -= OnSmeltingTick;
    }
    public void UpdateRecipeList()
    {
        var list = Addressables.LoadAssetsAsync<SmeltingRecipe>("SmeltingRecipe", x => { }).WaitForCompletion();
        var prefab = Addressables.LoadAssetAsync<GameObject>("UI/SmeltingRecipe").WaitForCompletion();
        foreach (var def in list)
        {
            var b = Instantiate(prefab, RecipeListUI);
            b.GetComponent<SmeltingRecipeUI>().InitialRecipeDisplay(def);
        }
    }
    public void Craft()
    {
        if (SelectedRecipe != null) Facility.GetComponent<ArcFurnace>().SetSmelt(SelectedRecipe);
        CraftingMask.SetActive(true);
        CraftFeedback.PlayFeedbacks();
        UpdateCraftButton();
    }
    public void UpdateCraftButton()
    {
        craft.SetActive(SelectedRecipe != null && SelectedRecipe.Match(CraftStation, gameObject, false));
    }
    void OnSmeltingTick(float percentage)
    {
        Bar.fillAmount = percentage;
    }
    void OnSmeltingDone()
    {
        CraftingMask.SetActive(false);
    }
    /*
     * ¼s¼½
     */
    public void OnClickRecipe(RecipeDefinition recipe)
    {
        if (recipe is SmeltingRecipe abstractAssemblingRecipe)
        {
            SelectedRecipe = abstractAssemblingRecipe;

        }
        ClickFeedback.PlayFeedbacks();
        UpdateCraftButton();
    }
}
