using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
public class WallTilemapMergee : FloorTilemapMergee
{
    protected override void MergeToTilemap()
    {
        var toWall = MapManager.Instance.wall;
        var fromWall = GetComponent<Tilemap>();
        var bounds = fromWall.cellBounds;
        int angle = AngleUtilities.RoundToNearest90(gameObject.ObjToRotZ()); //拼地牢的時候可能出現179.9999

        //旋轉Bounds
        var rotated = RotateBounds(bounds, angle);
        //位移Bounds
        var shifted = ShiftBounds(rotated, (Vector2Int)transform.position.RoundToInt());

        //旋轉Tiles
        var tiles = RotateArray(fromWall.GetTilesBlock(bounds), bounds.size.y, bounds.size.x, angle);

        toWall.SetTilesBlock(shifted, tiles.Select(x => x && x.name == "VoidFlag" ? null : x).ToArray());
    }

    /*protected override void MergeToTilemap()
    {
        var toWall = MapManager.Instance.wall;
        var fromWall = GetComponent<Tilemap>();
        var worldbound = transform.parent.GetComponent<DunGen.Tile>().Placement.LocalBounds;
        var bounds = new BoundsInt();
        bounds.SetMinMax(worldbound.min.RoundToInt(), worldbound.max.RoundToInt() + new Vector3Int(0, 0, 1));
        int angle = AngleUtilities.RoundToNearest90(gameObject.ObjToRotZ()); //拼地牢的時候可能出現179.9999

        //旋轉Bounds
        var rotated = RotateBounds(bounds, angle);
        //位移Bounds
        var shifted = ShiftBounds(rotated, (Vector2Int)transform.position.RoundToInt());

        //旋轉Tiles
        var tiles = RotateArray(fromWall.GetTilesBlock(bounds), bounds.size.y, bounds.size.x, angle);

        toWall.SetTilesBlock(shifted, tiles);
    }*/
}
