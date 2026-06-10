using Parts;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class AbstractAssemblingRecipe : RecipeDefinition
{
    public bool AssemblingTableOnly;
    public List<Modification> ModificationsRequired;
    public RecipeIngredient[] Ingredients;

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
    public abstract void OnCraft(ICraftStation CraftStation, GameObject ui);
    public abstract Sprite GetIcon();
    public virtual int GetAmount()
    {
        return 1;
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
    public override bool IsValid(ICraftStation CraftStation, GameObject ui)
    {
        var assemblingtable = AssemblingTableOnly ? ui.GetComponent<AssemblingRecipeUI>() : true;
        var player = ModificationsRequired.All(x => ui.GetComponent<BaseUI>().User.GetComponent<PlayerInventory>().Core.tags.GetPartTag<Soul>().modifications.Any(y => x.name == y.name));
        return assemblingtable && player;
    }
}
