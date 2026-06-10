using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Components;

public class InfinitySodaFountainUI : SodaFountainUI
{
    public Transform StockList;
    public GameObject RecipePrefab;
    protected override void Start()
    {
        input = Facility.GetComponent<StorageFacility>().storage[0];
        transform.Find("Input").GetComponent<ItemStorageUI>().SetStorage(Facility.GetComponent<StorageFacility>().storage[0]);
        var list = Addressables.LoadAssetsAsync<FluidDefinition>("Fluid", x => { }).WaitForCompletion();
        foreach (var f in list)
        {
            AddFluidStockToList(f);
        }
        input.OnStorageChange += ItemChange;
        UpdateCraftButton();
    }
    public void AddFluidStockToList(FluidDefinition fluid)
    {
        var go = Instantiate(RecipePrefab, StockList);
        go.GetComponent<FluidStockUI>().InitialRecipeDisplay(fluid);
    }
    public override bool CanProcess()
    {
        var stack = input.Items[0, 0];
        return stack?.definition is IHasFluid;
    }
    /*
     * ¼s¼½
     */
    public override void OnPressProcess()
    {
        var stack = input.Items[0, 0];
        var container = stack.definition as IHasFluid;
        stack.tags.RemoveAll(x => x.GetType() == typeof(FluidTag));
        stack.tags.Add(new FluidTag(Fluid, container.GetFluidCapacity(stack)));
        CraftFeedback.PlayFeedbacks();
    }
    public void OnClickLiquid(FluidDefinition fluid)
    {
        Fluid = fluid;
        lsmname.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = fluid.name;
        lsmdesc.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = fluid.name;
    }
}
