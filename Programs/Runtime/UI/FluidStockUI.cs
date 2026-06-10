using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class FluidStockUI : MonoBehaviour, IPointerClickHandler
{
    public FluidDefinition fluid;
    public LocalizeStringEvent lse;
    public void InitialRecipeDisplay(FluidDefinition fluid)
    {
        this.fluid = fluid;
        transform.GetChild(1).gameObject.GetComponent<Image>().sprite = fluid.GetDefaultIcon();
        lse.StringReference.TableEntryReference = fluid.name;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnClickLiquid", fluid);
    }
}
