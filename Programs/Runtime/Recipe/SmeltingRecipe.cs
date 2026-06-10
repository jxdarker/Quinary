using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

//可以用催化劑加速 螢石2 硼砂3 消耗機率0.2
public class SmeltingRecipe : RecipeDefinition
{
    public ItemDefinition Output;
    public RecipeIngredient[] Ingredients;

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
}
