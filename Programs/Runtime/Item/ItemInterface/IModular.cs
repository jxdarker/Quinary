using ItemLabels;
using ItemTags;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

public interface IModular
{
    public RepairType GetRepairableType();
    public PartTag GetPartTagByDisplayIndex(ItemStack itemStack, int index)
    {
        var type = GetPartTypeByDisplayIndex(itemStack, index);
        if (itemStack?.tags != null)
        {
            return itemStack.tags.GetPartTag(type);
        }
        return null;
    }
    public Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index);
    public void ChangePart(ItemStack itemStack, Type type, PartDefinition newpart, ItemDefinition material = null)
    {
        var remove = itemStack.tags.GetPartTags().Where(x => type.IsAssignableFrom(x.definition.GetType())).FirstOrDefault();
        itemStack.tags.Remove(remove);
        if (newpart != null) itemStack.tags.Add(new PartTag(newpart, material));
    }
    public void RemovePart(ItemStack itemStack, Type removeType)
    {
        var remove = itemStack.tags.GetPartTags().Where(x => removeType.IsAssignableFrom(x.definition.GetType())).FirstOrDefault();
        itemStack.tags.Remove(remove);
    }
    public void AddModification(ItemStack itemStack, Modification modification)
    {
        var part = itemStack.tags.GetPartTags().Where(x => modification.AvailablePart.IsAssignableFrom(x.definition.GetType())).FirstOrDefault();
        part.modifications.Add(modification);
    }
    public void RemoveModification(ItemStack itemStack, Type removeType)
    {
        var part = itemStack.tags.GetPartTags().Where(x => removeType.IsAssignableFrom(x.definition.GetType())).FirstOrDefault();
        part.modifications.RemoveAll(x => true);
    }
    public (int stability, int mesatude) GetStabilityAndMesatude(ItemStack stack) => DefaultStabilityAndMesatude(stack);
    public static (int stability, int mesatude) DefaultStabilityAndMesatude(ItemStack stack)
    {
        int Stability = 0;
        int Mesatude = 0;

        foreach (var tag in stack.tags.OfType<PartTag>())
        {
            var single = tag.GetSinglePartCost();
            Stability += single.stability;
            Mesatude += single.mesatude;
        }
        return (Stability, Mesatude);
    }

    //ÂÂ¤èªk
    protected static Sprite MergeSprite(params Sprite[] spritesToMerge)
    {
        Resources.UnloadUnusedAssets();

        var newTex = new Texture2D(24, 24);
        newTex.filterMode = FilterMode.Point;

        for (int x = 0; x < newTex.width; x++)
        {
            for (int y = 0; y < newTex.height; y++)
            {
                newTex.SetPixel(x, y, new Color(1, 1, 1, 0));
            }
        }
        for (int i = 0; i < spritesToMerge.Length; i++)
        {
            Rect rect = spritesToMerge[i].textureRect;
            for (int x = (int)rect.x; x < (int)rect.xMax; x++)
            {
                for (int y = (int)rect.y; y < (int)rect.yMax; y++)
                {
                    var color = spritesToMerge[i].texture.GetPixel(x, y).a == 0 ? newTex.GetPixel(x, y) : spritesToMerge[i].texture.GetPixel(x, y);
                    newTex.SetPixel(x, y, color);
                }
            }
        }
        newTex.Apply();
        var finalSprite = Sprite.Create(newTex, new Rect(0, 0, newTex.width, newTex.height), new Vector2(0f, 0f), 16);
        return finalSprite;
    }
}
