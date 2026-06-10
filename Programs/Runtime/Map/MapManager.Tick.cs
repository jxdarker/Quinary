using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Tilemaps;
using Destructible2D;
using MoreMountains.Tools;
using Random = UnityEngine.Random;
using TExtended;
using System.Linq;
using FunkyCode;

public partial class MapManager
{
    public bool DisableTick;
    List<(Vector3Int, TileBase)> tempFire = new ();
    List<(Vector3Int, TileBase)> tempGas = new ();
    List<(Vector3Int, TileBase)> tempCovering = new ();
    public void FixedUpdate()
    {
        if (DisableTick) return;
        if (GenerateEnemy && CurrentInfo != null && _spawnCounter >= CurrentInfo.SpawnCooldown && GameObject.FindGameObjectsWithTag("Enemy").Count() <= CurrentInfo.MaxEnemyAmount)
        {
            NaturalSpawnEntity(runtimeDungeon.Root.transform);
            _spawnCounter = 0;
        }
        _spawnCounter += Time.fixedDeltaTime;
    }
    public void IgniteTile(List<Vector3Int> poses)
    {
        foreach (var pos in poses)
        {
            var tile = covering.GetTile(pos);
            if (!fire.HasTile(pos) && tile is CoveringTile fluidtile && fluidtile.Flammable)
            {
                tempFire.Add(new (pos, FireTile));
            }
        }
    }
    public void PutOutTile(List<Vector3Int> poses)
    {
        foreach (var pos in poses)
        {
            if (fire.HasTile(pos))
            {
                tempFire.Add(new(pos, null));
            }
        }
    }
    public void UpdateFireMesh()
    {
        var collider = fire.gameObject.GetComponent<TilemapCollider2D>();
        var ps = fire.gameObject.GetComponent<ParticleSystem>();
        var shape = ps.shape;
        var createdmesh = collider.CreateMesh(false, false);
        if (createdmesh != null)
        {
            shape.enabled = true;
            shape.mesh = createdmesh;
            ps.Play();
            var emission = ps.emission;
            emission.rateOverTime = createdmesh.vertices.Length;
        }
        else
        {
            shape.enabled = false;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
    public IEnumerator Ticking()
    {
        while (true)
        {
            if (DisableTick)
            {
                yield return null;
                continue;
            }
            yield return TickFire();//2
            yield return TickGas();//2
            yield return TickCovering();//2
        }
    }
    public IEnumerator TickFire()
    {
        for (int i = fire.cellBounds.xMin; i <= fire.cellBounds.xMax; i++)
        {
            for (int j = fire.cellBounds.yMin; j <= fire.cellBounds.yMax; j++)
            {
                var firetile = fire.GetTile(new Vector3Int(i, j, 0));
                if (firetile)
                {
                    var ie = (firetile as FireTile).OnTick(covering, fire, new Vector3Int(i, j, 0));
                    tempFire = tempFire.Concat(ie).ToList();
                }
            }
        }
        yield return null;
        fire.SetTiles(tempFire.Select(x => x.Item1).ToArray(), tempFire.Select(x => x.Item2).ToArray());
        tempFire.Clear();
        UpdateFireMesh();
        yield return null;
    }

    public IEnumerator TickGas()
    {
        for (int i = gas.cellBounds.xMin; i <= gas.cellBounds.xMax; i++)
        {
            for (int j = gas.cellBounds.yMin; j <= gas.cellBounds.yMax; j++)
            {
                if (gas.GetTile(new Vector3Int(i, j, 0)) is TickableTile tickableTile && tickableTile.GetTickChance() >= Random.Range(0f, 1f))
                {
                    var ie = tickableTile.OnTick(gas, new Vector3Int(i, j, 0));
                    tempGas = tempGas.Concat(ie).ToList();
                }
            }
        }
        yield return null;
        gas.SetTiles(tempGas.Select(x => x.Item1).ToArray(), tempGas.Select(x => x.Item2).ToArray());
        tempGas.Clear();
        yield return null;
    }
    public IEnumerator TickCovering()
    {
        for (int i = covering.cellBounds.xMin; i <= covering.cellBounds.xMax; i++)
        {
            for (int j = covering.cellBounds.yMin; j <= covering.cellBounds.yMax; j++)
            {
                if (covering.GetTile(new Vector3Int(i, j, 0)) is CoveringTile tickableTile)
                {
                    var ie = tickableTile.OnTick(covering, fire , new Vector3Int(i, j, 0));
                    tempCovering = tempCovering.Concat(ie).ToList();
                    tempCovering = tempCovering.Concat(ie).ToList();
                }
            }
        }
        yield return null;
        covering.SetTiles(tempCovering.Select(x => x.Item1).ToArray(), tempCovering.Select(x => x.Item2).ToArray());
        tempCovering.Clear();
        yield return null;
    }
    /*
     * 倒氣體
     */
    public void PourGas(TileBase tileToFill, Vector2Int center, int left, int maxTry = 100)
    {
        PourGas(tileToFill, center, left, x => x == null, maxTry);
    }
    public void PourGas(TileBase tileToFill, Vector2Int center, int left, Predicate<TileBase> predicate, int maxTry)
    {
        StartCoroutine(PourCoroutine(tileToFill, center, left, predicate, maxTry, gas, false));
    }
    /*
     * 倒液體 未來要新增流體黏度
     */
    public void PourLiquid(TileBase tileToFill, Vector2Int center, int left, int maxTry = 100)
    {
        PourLiquid(tileToFill, center, left, x => x == null, maxTry);
    }
    public void PourLiquid(TileBase tileToFill, Vector2Int center, int left, Predicate<TileBase> predicate, int maxTry)
    {
        StartCoroutine(PourCoroutine(tileToFill, center, left, predicate, maxTry, covering));
    }
    private IEnumerator PourCoroutine(TileBase tileToFill, Vector2Int center, int left, Predicate<TileBase> predicate, int maxTry, Tilemap map, bool needFloor = true)
    {
        while (maxTry > 0 && left > 0)
        {
            if (FindFirstNullTile(map, center, Random.Range(0f,360f).RotZToDir() * 0.5f, tileToFill, predicate, needFloor))
            {
                left--;
                yield return null;
            }
            else
            {
                maxTry--;
            }
        }
    }
    bool FindFirstNullTile(Tilemap tilemap, Vector2Int center, Vector2 dir, TileBase tileToFill, Predicate<TileBase> predicate, bool needFloor = true)
    {
        Vector3 pos = tilemap.CellToWorld(center.ZeroZ()) + new Vector3(0.25f, 0.25f);
        for (int i = 0;i < 30;i++)
        {
            var posInt = tilemap.WorldToCell(pos);
            var wallok = CheckIsSolidWallEmpty(pos);
            var floorok = needFloor ? floor.GetTile(floor.WorldToCell(pos)) != null : true;
            if (wallok && floorok)
            {
                if (predicate(tilemap.GetTile(posInt)))
                {
                    tilemap.SetTile(posInt, tileToFill);
                    return true;
                }
                pos += dir.ZeroZ();
            }
            else return false;
        }
        return false;
    }
    public static bool CheckIsSolidWallEmpty(Vector2 center)
    {
        var color = MapManager.Instance.wall.GetComponent<D2dDestructible>().SampleAlphaWorld(center);
        if (color.a == 0) return true;
        else return false;
    }
}

/*舊方法
private IEnumerator PourCoroutine(TileBase tileToFill, Vector2Int center, int left, Predicate<TileBase> predicate, int maxTry, Tilemap map, bool needFloor = true, bool needWallEmpty = true)
{
    List<Vector2Int> posList = new() { new(0, 0) };
    var Try = 0;
    while (true)
    {
        var min = FindMinMagnitude(posList);

        if (min.x == 0) posList.Add(new(0, min.y + 1)); //加入新的可能
        if (min.x <= min.y) posList.Add(new(min.x + 1, min.y)); //換下一個

        posList.Remove(min); //x = y的話這一列就填完了

        foreach (var vec in GetSymmetryPoints(center, min.x, min.y)) //找好要填哪一個後開始填入
        {
            if (left > 0 && Try <= maxTry)
            {
                if (TryPourOnOneTile(tileToFill, vec, predicate, map, needWallEmpty, needFloor)) left--;
                Try++;
            }
            else yield break;
        }

        yield return null;
    }
}
private bool TryPourOnOneTile(TileBase tileToFill, Vector2Int pos, Predicate<TileBase> predicate, Tilemap map, bool needWallEmpty, bool needFloor)
{
    var pos3 = pos.ZeroZ();
    var wallok = needWallEmpty ? CheckIsSolidWallEmpty(map.CellToWorld(pos3) + new Vector3(0.25f, 0.25f)) : true;
    var floorok = needFloor ? floor.GetTile(map.WorldToCell(map.CellToWorld(pos3) + new Vector3(0.25f, 0.25f))) != null : true;
    if (predicate(map.GetTile(pos3)) && floorok && wallok)
    {
        map.SetTile(pos3, tileToFill);
        return true;
    }
    return false;
}
private IEnumerable<Vector2Int> GetSymmetryPoints(Vector2Int center, int x, int y)
{
    yield return center + new Vector2Int(x, y);
    yield return center + new Vector2Int(x, -y);
    yield return center + new Vector2Int(-x, y);
    yield return center + new Vector2Int(-x, -y);
    yield return center + new Vector2Int(y, x);
    yield return center + new Vector2Int(y, -x);
    yield return center + new Vector2Int(-y, x);
    yield return center + new Vector2Int(-y, -x);
}
private Vector2Int FindMinMagnitude(List<Vector2Int> vectors)
{
    if (vectors == null || vectors.Count == 0)
    {
        throw new System.ArgumentException("Input list is null or empty.");
    }

    Vector2Int minVector = vectors[0];
    float minMagnitude = minVector.magnitude;

    for (int i = 1; i < vectors.Count; i++)
    {
        float magnitude = vectors[i].magnitude;
        if (magnitude < minMagnitude)
        {
            minMagnitude = magnitude;
            minVector = vectors[i];
        }
    }

    return minVector;
}*/