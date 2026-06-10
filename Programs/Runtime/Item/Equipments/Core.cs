using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Core : ModularItem, IEquipment
{
    public EquipmentType EquipmentType => EquipmentType.Core;

    public override Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index)
    {
        return index switch
        {
            0 => typeof(Soul),  //不可更改 每打贏一隻boss可以多加一個能力 不耗穩定形下
            1 => typeof(RobofunctorInterface), //在此裝機能 決定穩定形下上限
            2 => typeof(CentralProcessor), //負責PatternBoard上的改裝
            _ => null
        };
    }
}
