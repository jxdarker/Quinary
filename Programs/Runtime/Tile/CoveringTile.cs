using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CoveringTile : OdorEffectTile
{
    public float Friction = 1;
    public float VelocityFactor = 1;
    public bool Conductive;
    public float BurnOutChance;
    public int Viscosity = 1; //¥¼¹ê§@

    public IEnumerable<(Vector3Int, TileBase)> OnTick(Tilemap covering, Tilemap fire, Vector3Int pos)
    {
        if (Flammable)
        {
            if (fire.HasTile(pos) && BurnOutChance > Random.value)
            {
                yield return (pos, null);
            }
        }
    }
}
