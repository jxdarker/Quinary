using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemInfoSlider : MonoBehaviour
{
    public RectTransform Text;
    public RectTransform Rect;
    public void OnChange(float val)
    {
        var delta = Text.sizeDelta.y - Rect.sizeDelta.y;
        if (delta > 0)
        {
            val -= 0.5f;
            Text.anchoredPosition = new Vector3(0, delta * val, 0);
        }
    }
}