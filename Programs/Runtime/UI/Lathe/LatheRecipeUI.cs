using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class LatheRecipeUI : MonoBehaviour, IPointerClickHandler
{
    public ShowInUIRecipe recipe;
    public LocalizeStringEvent lse;
    public void InitialRecipeDisplay(ShowInUIRecipe recipe)
    {
        this.recipe = recipe;
        transform.GetChild(1).gameObject.GetComponent<Image>().sprite = recipe.GetRecipeIcon();
        lse.StringReference.TableReference = recipe.GetNameLocalizationTable();
        lse.StringReference.TableEntryReference = recipe.GetUnlocalizedNameKey();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnClickRecipe", recipe);
    }
}