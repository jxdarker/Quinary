using System.Collections;
using System.Collections.Generic;
using TExtended;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Tilemaps;

public class FireTile : Tile
{
    public IEnumerable<(Vector3Int, TileBase)> OnTick(Tilemap covering, Tilemap fire, Vector3Int pos)
    {
        var ct = covering.GetTile(pos);
        if (ct is CoveringTile ctct && ctct.Flammable)
        {
            var neighbors = RectUtils.GetNeighbourPositions(pos);
            foreach (var neighbor in neighbors)
            {
                if (!fire.HasTile(neighbor) && covering.GetTile(neighbor) is CoveringTile ft && ft.Flammable)
                {
                    yield return (neighbor, MapManager.Instance.FireTile);
                }
            }
        }
        else
        {
            yield return (pos, null);
        }
    }
}
