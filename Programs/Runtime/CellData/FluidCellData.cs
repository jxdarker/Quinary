using System.Collections;
using System.Collections.Generic;
using TExtended;
using UnityEngine;

[CreateAssetMenu(menuName = "CellData/FluidCellData", fileName = "New MyCellData")]
public class FluidCellData : CellData
{
    public bool Burning;
    public int Amount;
}
