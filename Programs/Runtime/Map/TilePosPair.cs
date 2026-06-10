using UnityEngine;
using UnityEngine.Tilemaps;

public struct TilePosPair
{
    public TileBase Tile;
    public Vector3Int Pos;

    public TilePosPair(Vector3Int pos, TileBase tile)
    {
        Pos = pos;
        Tile = tile;
    }
}