using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum ItemContainerFilterType
{
    None = 0,
    Equipment = 1,
    ItemContainer = 2,
    Satchel = 4,         //炸彈等投擲物
    Pouch = 8,           //合成材料
    Belt = 16,           //小刀 電池 流體
    Quiver = 32,         //劍 杖 箭
    Fluid = 64,          //流體
}
