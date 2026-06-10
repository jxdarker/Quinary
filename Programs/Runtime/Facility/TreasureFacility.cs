using DunGen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreasureFacility : AbstractTreasureGeneration
{
    public SlotLootTable Table;
    public override void Process(RandomStream randomStream)
    {
        if (Table) Table.SpawnLootItemStorage(GetComponent<StorageFacility>().storage[0]);
    }
}
