using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartUI : MonoBehaviour
{
    public ItemStack stack;
    public List<PartSlot> focusItem;
    public int NowFocus;
    public Text Stability;
    public Text Mesatude;

    public PartSlot NowFocusPart { get => focusItem[NowFocus]; }
    public void UpdatePartsDisplay(ItemStack stack)
    {
        this.stack = stack;
        for (int i = 0; i < 4; i++)
        {
            Type type = null;
            PartTag part = null;
            if (stack != null && stack.definition is IModular modular)
            {
                part = modular.GetPartTagByDisplayIndex(stack, i);
                type = modular.GetPartTypeByDisplayIndex(stack, i);
            }
            focusItem[i].UpdatePartSlot(type, part);
        }
    }
    public void UpdateStabilityAndMesatude(ItemStack stack)
    {
        if (stack?.definition is IModular modular)
        {
            var twoval = modular.GetStabilityAndMesatude(stack);
            Stability.text = twoval.stability.ToString();
            Mesatude.text = twoval.mesatude.ToString();
        }
        else
        {
            Stability.text = "-";
            Mesatude.text = "-";
        }
    }
    /*
     * ¼s¼½
     */
    public void OnItemChange(ItemStack stack)
    {
        UpdatePartsDisplay(stack);
        UpdateStabilityAndMesatude(stack);
    }
    public void OnItemChangeEmpty()
    {
        UpdatePartsDisplay(null);
        UpdateStabilityAndMesatude(null);
    }
    public void OnClickPart((Type definition, PartTag part) args)
    {
        var index = focusItem.FindIndex(x => x.type == args.definition);
        NowFocus = index;
    }
}
