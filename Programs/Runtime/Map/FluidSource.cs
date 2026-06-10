using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FluidSource : MonoBehaviour
{
    public TileBase tile;
    private float _counter = 9999;
    public float Invterval;
    public int Amount;
    public bool IsGas;
    void FixedUpdate()
    {
        if (_counter > Invterval)
        {
            var pos = (Vector2Int)MapManager.Instance.covering.WorldToCell(transform.position);
            if (IsGas) MapManager.Instance.PourGas(tile, pos, Amount);
            else MapManager.Instance.PourLiquid(tile, pos, Amount);
            _counter = 0;
        }
        _counter += Time.fixedDeltaTime;
    }
}
