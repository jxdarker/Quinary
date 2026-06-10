using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Equipment : ModularItem, IEquipment
{
    [SerializeField]
    private EquipmentType _equipmentType;
    public EquipmentType EquipmentType { get => _equipmentType; }
}
