using Destructible2D;
using DunGen;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class MapManager
{
    public LevelInfo CurrentInfo => Series?.LevelInfos?[GameManager.Instance.SaveData.CurrentLevel];
    public bool GenerateEnemy;
    public bool GenerateTrap;
    public GameObject NaturalSpawnEntity(Transform root)
    {
        int RandomWeight = Random.Range(1, CalculateTotalWeight(CurrentInfo.SpawnInfos));

        var index = CalculateIndexOfNearestWeight(CurrentInfo.SpawnInfos, RandomWeight);
        return Instantiate(CurrentInfo.SpawnInfos[index].Entity, CalculateRandomPosition(), Quaternion.identity, root);
    }
    private int CalculateTotalWeight(List<SpawnEntry> entries) => entries.Sum(x => x.Weight);
    private int CalculateIndexOfNearestWeight(List<SpawnEntry> entries, int maxweight)
    {
        int AccumulateWeight = 0;
        int index = 0;
        foreach (var entry in entries)
        {
            AccumulateWeight += entry.Weight;
            if (AccumulateWeight > maxweight) break;
            index++;
        }
        return index;
    }
    private Vector3 CalculateRandomPosition()
    {
        var bounds = floor.cellBounds;
        while (true)
        {
            var randx = Random.Range(bounds.xMin, bounds.xMax);
            var randy = Random.Range(bounds.yMin, bounds.yMax);
            var randpos = new Vector2Int(randx, randy);
            var worldpos = floor.CellToWorld(randpos.ZeroZ());
            if (floor.GetTile(randpos.ZeroZ()) != null)
            {
                Collider2D[] colliders = new Collider2D[0];
                Physics2D.OverlapCircle(worldpos, 1f, PhysicsUtilities.DefaultAndWall, colliders);
                if (colliders.Length == 0)
                {
                    return worldpos;
                }
            }
        }
    }
    public void PlaceTrap(Transform root)
    {
        var bounds = floor.cellBounds;
        for (int i = 0;i < CurrentInfo.TrapAmountMedian;i++)
        {
            var randtrap = Random.Range(0, CurrentInfo.TrapInfos.Count);
            var info = CurrentInfo.TrapInfos[randtrap];

            var randx = Random.Range(bounds.xMin, bounds.xMax);
            var randy = Random.Range(bounds.yMin, bounds.yMax);
            var randpos = new Vector2Int(randx, randy);

            if (floor.GetTile(randpos.ZeroZ()) != null && !TrapTiles.Contains(randpos))
            {
                Instantiate(info.Trap, randpos.ZeroZ() + new Vector3(0.5f, 0.5f), Quaternion.identity, root);
            }
            TrapTiles.Add(randpos);
        }
    }
}
