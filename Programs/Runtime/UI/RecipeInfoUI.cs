using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.Localization.Components;

public class RecipeInfoUI : MonoBehaviour
{
    public LocalizeStringEvent Name;
    public LocalizeStringEvent Desc;
    public void UpdateRecipeInfoDisplay(RecipeDefinition recipe)
    {
        var precipe = recipe as PartRecipe;
        Name.SetTable(precipe.GetNameLocalizationTable());
        Name.SetEntry(precipe.GetUnlocalizedNameKey());
        Desc.SetEntry(precipe.GetUnlocalizedDescKey());

        var root = transform.GetChild(3);
        for (int i = 0;i < 4;i++)
        {
            root.GetChild(i).gameObject.SetActive(false);
        }
        if (precipe.ingredient is MaterialIngredient mi)
        {
            var icons = mi.type.GetIcons().ToList();
            for (int i = 0; i < icons.Count; i++)
            {
                root.GetChild(i).gameObject.SetActive(true);
                root.GetChild(i).GetChild(0).GetComponent<Image>().SetSprite(icons[i]);
                root.GetChild(i).GetChild(1).GetComponent<Text>().text = mi.GetAmount().ToString();
                root.GetChild(i).GetChild(2).GetComponent<Text>().text = mi.GetRequirementText();
            }
        }
        else
        {
            root.GetChild(0).gameObject.SetActive(true);
            root.GetChild(0).GetChild(0).GetComponent<Image>().SetSprite(precipe.ingredient?.GetIcon());
            root.GetChild(0).GetChild(1).GetComponent<Text>().text = precipe.ingredient.GetAmount().ToString();
            root.GetChild(0).GetChild(2).GetComponent<Text>().text = precipe.ingredient.GetRequirementText();
        }
    }
    public void OnClickRecipe(RecipeDefinition recipe)
    {
        UpdateRecipeInfoDisplay(recipe);
    }
}
