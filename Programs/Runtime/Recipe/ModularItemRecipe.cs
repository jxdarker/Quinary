using ItemTags;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ModularItemRecipe : AbstractAssemblingRecipe
{
    public Sprite Icon;
    public ItemDefinition Result;

    public override Sprite GetIcon()
    {
        return Icon;
    }
    public override bool Craft(ICraftStation CraftStation, GameObject ui, bool ignoredinput = false)
    {
        OnCraft(CraftStation, ui);

        var storage = CraftStation.GetStorage(0);
        var inputs = storage.Items.Cast<ItemStack>().ToList();

        var stack = new ItemStack(Result);

        if (!ignoredinput)
        {
            bool find = false;
            int[] ansPair = new int[] { -1, -1, -1, -1 };
            CheckIngredients(ref find, inputs, 0, new int[] { -1, -1, -1, -1 }, ref ansPair);
            for (int i = 0; i < Ingredients.Length; i++)
            {
                var inputItemStack = inputs[ansPair[i]];
                if (Ingredients[i] is MaterialPartTagIngredient mpti)
                {
                    stack.tags.Add(new PartTag(mpti.Part, inputItemStack.definition));
                }
                else if (Ingredients[i] is MultipleItemPartTagIngredient mipti)
                {
                    var def = mipti.ItemPartPairs.Keys.Where(x => x.name == inputItemStack.definition.name).First(); //因為Addressables裡的Reference和直接給的Reference有可能不一樣
                    stack.tags.Add(new PartTag(mipti.ItemPartPairs[def]));
                }

                Ingredients[i].Consume(storage, inputItemStack);
            }
        }
        CraftStation.GetStorage(1).AddItem(stack);
        return true;
    }
    public override void OnCraft(ICraftStation CraftStation, GameObject ui)
    {

    }
}
