using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Components;

public class SodaFountainUI : BaseUI
{
    public ItemStorage input;
    public FluidDefinition Fluid;
    public GameObject craft;
    public GameObject lsmname;
    public GameObject lsmdesc;
    public MMF_Player CraftFeedback;
    protected virtual void Start()
    {
        Fluid = Facility.GetComponent<SodaFountain>().Fluid;
        input = Facility.GetComponent<StorageFacility>().storage[0];
        transform.Find("Input").GetComponent<ItemStorageUI>().SetStorage(Facility.GetComponent<StorageFacility>().storage[0]);

        input.OnStorageChange += ItemChange;
        lsmname.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = Fluid.name;
        lsmdesc.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = Fluid.name;

        UpdateCraftButton();
    }
    protected virtual void OnDestroy()
    {
        input.OnStorageChange -= ItemChange;
    }
    public virtual bool CanProcess()
    {
        var stack = input.Items[0, 0];
        return stack?.definition is IHasFluid ifs && ifs.CanAdd(stack, Fluid, ifs.GetFluidCapacity(stack) - ifs.GetCurrentFluidAmount(stack));
    }
    public virtual void UpdateCraftButton()
    {
        craft.SetActive(CanProcess());
    }
    /*
     * ¼s¼½
     */
    public virtual void ItemChange()
    {
        UpdateCraftButton();
    }
    public virtual void OnPressProcess()
    {
        var stack = input.Items[0, 0];
        var ifs = stack.definition as IHasFluid;
        ifs.AddFluid(stack, Fluid, ifs.GetFluidCapacity(stack) - ifs.GetCurrentFluidAmount(stack));
        CraftFeedback.PlayFeedbacks();
    }
}
