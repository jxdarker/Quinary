using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;


public class CircuitComponentStyle
{
    [PreviewField]
    public Sprite Sprite;

    [OnValueChanged("ChangeTileInfos1")]
    public Vector2Int spriteSize;

    [HideInInspector]
    public ParamType[,] TileInfos;

    [OnValueChanged("ChangeTileInfos2")]
    [SerializeField]
    [HorizontalGroup(Width = 200)]
    private ParamType[,] TileInfosForDisplay;

    private void ChangeTileInfos1()
    {
        TileInfos = new ParamType[spriteSize.x + 2, spriteSize.y + 2];
        TileInfosForDisplay = new ParamType[spriteSize.x + 2, spriteSize.y + 2];
    }
    private void ChangeTileInfos2()
    {
        for (int i = 0; i < TileInfosForDisplay.GetLength(0); i++)
        {
            for (int j = 0; j < TileInfosForDisplay.GetLength(1); j++)
            {
                TileInfos[i, TileInfosForDisplay.GetLength(1) - j - 1] = TileInfosForDisplay[i, j];
            }
        }
    }
}

