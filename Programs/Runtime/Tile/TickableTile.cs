using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public interface TickableTile
{
    public float GetTickChance();
    public IEnumerable<(Vector3Int, TileBase)> OnTick(Tilemap map, Vector3Int pos);
}
