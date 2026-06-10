using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PartSlot : MonoBehaviour, IPointerClickHandler
{
    public Type type;
    public PartTag part;
    public void UpdatePartSlot(Type type, PartTag part)
    {
        this.type = type;
        this.part = part;
        if (type == null)
        {
            gameObject.SetActive(false);
        }
        else if (part != null)
        {
            gameObject.SetActive(true);
            transform.GetChild(0).gameObject.GetComponent<Image>().sprite = part.definition.Icon;
        }
        else
        {
            gameObject.SetActive(true);
            transform.GetChild(0).gameObject.GetComponent<Image>().sprite = Addressables.LoadAssetAsync<Sprite>("PartRecipeIcon[Empty]").WaitForCompletion();
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnClickPart", (type, part));
    }
}
