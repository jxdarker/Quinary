using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;
using MoreMountains.Tools;
public class DarkMazeRoom : KeySpawnableRoom
{
    public BoundsInt MazeBound;
    public BoundsInt FinalBound;
    public GameObject cabinet;
    public SlotLootTable table;
    public GameObject TreasureInstance;
    public int TryAmount;

    void Start()
    {
        var bounds = MazeBound;
        bounds.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));

        var bounds2 = FinalBound;
        bounds2.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));

        List<Vector3Int> path = new();
        //GenerateRandomWalkPath(bounds);
        GenerateCabinet(path, bounds);
        GenerateTreasure(path, bounds2);

    }

    void GenerateTreasure(List<Vector3Int> path, BoundsInt bounds)
    {
        var treasure = table.SpawnSingleLoot();

        while (true)
        {
            int x = Random.Range(bounds.xMin, bounds.xMax);
            int y = Random.Range(bounds.yMin, bounds.yMax);
            Vector3Int newPos = new(x, y, 0);
            
            if (!path.Contains(newPos))
            {
                TreasureInstance = ItemFacility.CreateGameObject(treasure, newPos + new Vector3(0.5f, 0.5f, 0), transform);
                spawnables.Add(TreasureInstance.GetComponent<ItemFacility>());
                break;
            }
        }
    }

    /*List<Vector3Int> GenerateRandomWalkPath(BoundsInt bounds)
    {
        List<Vector3Int> path = new();

        path.Add(startPoint);

        Vector3Int currentPos = startPoint;
        int noNewPositionCount = 0; // Counter for failed attempts to add new positions
        for (int count = 0; count < 80; count++)
        {
            if (noNewPositionCount > 4) break;
            Vector3Int nextStep = GetRandomStep();

            int steps = Random.Range(1, 5); // Random steps between 3 and 8

            for (int i = 0; i < steps; i++)
            {
                Vector3Int newPos = currentPos + nextStep;
                if (!path.Contains(newPos) && bounds.Contains(newPos))
                {
                    path.Add(newPos);
                    currentPos = newPos;
                    noNewPositionCount = 0;
                }
            }

            noNewPositionCount++;

            if (path.Count < minLength)
            {
                continue; // Continue the loop
            }
            else if (path.Count >= maxLength)
            {
                break; // Exit the loop
            }
            else if (Random.Range(0f, 1f) < 0.5f)
            {
                break;
            }
        }
        return path;
    }*/

    void GenerateCabinet(List<Vector3Int> path, BoundsInt bounds)
    {
        List<(Vector3, Quaternion)> instantiatePositions = new();

        for (int count = 0; count < TryAmount; count++)
        {
            bool placed = false;

            for (int count2 = 0; count2 < 10 && !placed; count2++)
            {
                int x = Random.Range(bounds.xMin, bounds.xMax - 3);
                int y = Random.Range(bounds.yMin, bounds.yMax - 3);
                Vector3Int start = new(x, y, 0);

                bool horizontal = Random.Range(0, 2) == 0;
                List<Vector3Int> cabinetPositions = new();
                for (int i = 0; i < 4; i++)
                {
                    cabinetPositions.Add(horizontal ? new Vector3Int(start.x + i, start.y, start.z) : new Vector3Int(start.x, start.y + i, start.z));
                }

                bool canPlace = true;
                foreach (var pos in cabinetPositions)
                {
                    if (!bounds.Contains(pos) || path.Contains(pos))
                    {
                        canPlace = false;
                        break;
                    }
                }

                if (canPlace)
                {
                    path.AddRange(cabinetPositions);
                    var pos = horizontal ? new Vector3(start.x + 2f, start.y + 0.5f, start.z) : new Vector3(start.x + 0.5f, start.y + 2f, start.z);
                    var rot = horizontal ? Quaternion.Euler(0, 0, 90): Quaternion.Euler(0, 0, 0);
                    instantiatePositions.Add((pos, rot));
                    placed = true;
                }
            }
        }
        foreach (var go in instantiatePositions)
        {
            Instantiate(cabinet,go.Item1, go.Item2, transform);
        }
    }
    void OnDrawGizmosSelected()
    {
        var bounds = new BoundsInt();
        bounds.SetMinMax(new Vector3Int(MazeBound.xMin, MazeBound.yMin, 0), new Vector3Int(MazeBound.xMax, MazeBound.yMax, 1));
        bounds.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));
        
        var bounds2 = new BoundsInt();
        bounds2.SetMinMax(new Vector3Int(FinalBound.xMin, FinalBound.yMin, 0), new Vector3Int(FinalBound.xMax, FinalBound.yMax, 1));
        bounds2.RotateAndShiftBounds(transform.position.RoundToInt(), AngleUtilities.RoundToNearest90(transform.rotation.QuatToRotZ()));

        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(bounds.center, bounds.size);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(bounds2.center, bounds2.size);

        //Gizmos.color = Color.white;
        //Gizmos.DrawWireCube(startPoint- new Vector3(0.5f, 0.5f, 0.5f), new Vector3(1, 1, 1));
    }
}
