using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
/*
[CustomPreview(typeof(ItemDefinition))]
public class ItemDefinitionPreview : ObjectPreview
{
    public override bool HasPreviewGUI()
    {
        return true;
    }

    public override void OnPreviewGUI(Rect r, GUIStyle background)
    {
        var definition = target as ItemDefinition;
        var sprite = definition.GetDefaultIcon();
        var croppedTexture = new Texture2D((int)sprite.rect.width, (int)sprite.rect.height);

        var pixels = sprite.texture.GetPixels((int)sprite.textureRect.x,
                                                (int)sprite.textureRect.y,
                                                (int)sprite.textureRect.width,
                                                (int)sprite.textureRect.height);

        croppedTexture.SetPixels(pixels);
        croppedTexture.Apply();

        EditorGUI.DrawTextureTransparent(r, croppedTexture, ScaleMode.ScaleToFit);
    }
}
*/