using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirenix.Utilities;

public abstract class ModularItem : ItemDefinition, IModular
{
    public abstract Type GetPartTypeByDisplayIndex(ItemStack itemStack, int index);

    public virtual RepairType GetRepairableType() => RepairType.None;
}