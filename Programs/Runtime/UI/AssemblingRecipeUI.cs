using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AssemblingRecipeUI : MonoBehaviour, IPointerClickHandler
{
    public AbstractAssemblingRecipe recipe;
    public void InitialRecipeDisplay(AbstractAssemblingRecipe recipe)
    {
        this.recipe = recipe;
        for (int i = 0; i < 4; i++)
        {
            var c = transform.GetChild(0).GetChild(i);
            if (recipe.Ingredients.Length > i)
            {
                c.GetChild(0).GetComponent<Image>().sprite = recipe.Ingredients[i].GetIcon();
                c.GetChild(1).GetComponent<Text>().text = recipe.Ingredients[i].GetAmount().ToString();
                c.GetChild(2).GetComponent<Text>().text = recipe.Ingredients[i].GetRequirementText();
            }
            else
            {
                c.gameObject.SetActive(false);
            }
        }
        var output = transform.GetChild(0).GetChild(4);

        output.GetChild(0).GetComponent<Image>().sprite = recipe.GetIcon();
        output.GetChild(1).GetComponent<Text>().text = recipe.GetAmount().ToString();

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnClickRecipe", recipe);
    }
}
