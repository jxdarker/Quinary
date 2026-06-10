using DunGen;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TreasureGeneration : AbstractTreasureGeneration
{
    public SlotLootTable Table;
    [MinMaxSlider(1, 10)]
    public Vector2Int MinMax;
    public override void Process(RandomStream randomStream)
    {
        var gftm = GetComponent<Tilemap>();
        var positions = GenerationUtilities.GetTilePositionsOfTile(gftm, "TreasureFlag");
        var positionsc = RandomUtilities.GetRandomCombination(positions, 2);

        foreach (var position in positionsc)
        {
            if (Table) ItemFacility.CreateGameObject(Table.Get(), position, MapManager.Instance.Root);
        }
    }
}
