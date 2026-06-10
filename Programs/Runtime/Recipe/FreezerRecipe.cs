using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FreezerRecipe : RecipeDefinition
{
    public RecipeIngredient[] Ingredients;
    public ItemDefinition Output;

    public int Amount;
    public float RecipeTime;

    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        OnCraft(CraftStation, ui);

        var storage = CraftStation.GetStorage(0);
        var inputs = storage.Items.Cast<ItemStack>().ToList();

        if (!ignoredinput)
        {
            bool find = false;
            int[] ansPair = new int[] { -1, -1, -1, -1 };
            CheckIngredients(ref find, inputs, 0, new int[] { -1, -1, -1, -1 }, ref ansPair);
            for (int i = 0; i < Ingredients.Length; i++)
            {
                Ingredients[i].Consume(storage, inputs[ansPair[i]]);
            }
        }
        return true;
    }
    public void OnCraft(ICraftStation CraftStation, GameObject ui)
    {
        CraftStation.GetStorage(1).AddItem(new ItemStack(Output, Amount));
    }
    public Sprite GetIcon()
    {
        return Output.GetDefaultIcon();
    }
    public int GetAmount()
    {
        return Amount;
    }

    public override bool Match(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        List<ItemStack> inputs = CraftStation.GetStorage(0).Items.Cast<ItemStack>().ToList();
        if (!ignoredinput)
        {
            bool find = false;
            int[] ansPair = new int[] { -1, -1, -1, -1 };
            CheckIngredients(ref find, inputs, 0, new int[] { -1, -1, -1, -1 }, ref ansPair);
            return find;
        }
        return true;
    }

    /*
     * 輸入物品 輸出Ingredient分別對到inputs的index 找到find會回傳true 並將ingredients和inputs的index的對應儲存於ansPair
     */
    protected void CheckIngredients(ref bool find, List<ItemStack> inputs, int currentIngerdientIndex, int[] indexPair, ref int[] ansPair)
    {
        if (currentIngerdientIndex == Ingredients.Length)
        {
            ansPair = indexPair;
            find = true;
        }
        if (find) return;

        for (int i = 0; i < 4; i++)
        {
            if (!indexPair.Contains(i) && Ingredients[currentIngerdientIndex].Match(inputs[i]))
            {
                indexPair[currentIngerdientIndex] = i;
                CheckIngredients(ref find, inputs, currentIngerdientIndex + 1, indexPair, ref ansPair);
            }
        }
    }
    public float GetRecipeTime(ItemStack Catalyst)
    {
        var speed = Catalyst.definition.name switch
        {
            "Borax" => 2f,
            "Fluorite" => 1.5f,
            _ => 1f
        };
        return RecipeTime / speed;
    }
}
