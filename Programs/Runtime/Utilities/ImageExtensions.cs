using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public static class ImageExtensions
{
    public static void SetSprite(this Image image, Sprite sprite, Material material = null)
    {
        if (sprite != null)
        {
            image.gameObject.SetActive(true);
            image.sprite = material == null ? sprite : null;
            image.material = material;
        }
        else image.gameObject.SetActive(false);
    }
}
