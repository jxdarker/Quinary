using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectorUI : MonoBehaviour
{
    public List<PartSlot> focusItem;
    public int NowFocus;
    public PartSlot NowFocusPart { get => focusItem[NowFocus]; }

    public void OnClickPart((Type definition, PartTag part) args)
    {
        var index = focusItem.FindIndex(x => x == gameObject);
        NowFocus = index;
        transform.position = gameObject.transform.position;
        Debug.Log("ya");
    }
}
