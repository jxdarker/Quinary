using System.Collections;
using System.Collections.Generic;
using TExtended;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GasTile : OdorEffectTile, TickableTile
{
    public float TickChance;
    public float DisappearChance;
    public float Visibility; // >1 玩家就看不到了
    public bool Comburant; //若非助燃物火會直接熄滅
    public float GetTickChance() => TickChance;

    public IEnumerable<(Vector3Int, TileBase)> OnTick(Tilemap gas, Vector3Int pos)
    {
        var neighbors = RectUtils.GetNeighbourPositions(pos);

        List<Vector3Int> emptyNeighbors = new List<Vector3Int>();
        if (!gas.HasTile(neighbors[0]) && MapManager.CheckIsSolidWallEmpty(gas.CellToWorld(neighbors[0]) + new Vector3(0.25f, 0.25f))) emptyNeighbors.Add(neighbors[0]);
        if (!gas.HasTile(neighbors[1]) && MapManager.CheckIsSolidWallEmpty(gas.CellToWorld(neighbors[1]) + new Vector3(0.25f, 0.25f))) emptyNeighbors.Add(neighbors[1]);
        if (!gas.HasTile(neighbors[2]) && MapManager.CheckIsSolidWallEmpty(gas.CellToWorld(neighbors[2]) + new Vector3(0.25f, 0.25f))) emptyNeighbors.Add(neighbors[2]);
        if (!gas.HasTile(neighbors[3]) && MapManager.CheckIsSolidWallEmpty(gas.CellToWorld(neighbors[3]) + new Vector3(0.25f, 0.25f))) emptyNeighbors.Add(neighbors[3]);

        switch (emptyNeighbors.Count)
        {
            case 4:
            case 3:
                if (DisappearChance > Random.value)
                {
                    yield return (pos, null);
                }
                else
                {
                    Vector3Int newPos1 = emptyNeighbors[Random.Range(0, emptyNeighbors.Count - 1)];
                    yield return (pos, null);
                    yield return (newPos1, this);
                }
                break;
            case 2:
            case 1:
                Vector3Int newPos2 = emptyNeighbors[Random.Range(0, emptyNeighbors.Count - 1)];
                yield return (pos, null);
                yield return (newPos2, this);
                break;

            case 0:
                break;
        }
    }
}
