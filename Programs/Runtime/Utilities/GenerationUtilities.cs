using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class GenerationUtilities
{
    public static Vector3Int? SelectRandomPos(List<Vector3Int> poses, Func<Vector3Int, bool> predicate, int maxTime = 0)
    {
            if (poses == null || poses.Count == 0)
            {
                Debug.LogWarning("poses 為空或未提供有效的座標集合！");
                return Vector3Int.zero;
            }

            System.Random random = new System.Random();
            int attempts = 0;

            while (true)
            {
                // 隨機選擇一個點
                Vector3Int randomPos = poses[random.Next(poses.Count)];

                // 檢查該點是否符合條件
                if (predicate(randomPos))
                {
                    return randomPos;
                }

                // 如果有最大嘗試次數，增加計數並檢查是否超過
                if (maxTime > 0)
                {
                    attempts++;
                    if (attempts >= maxTime)
                    {
                        Debug.LogWarning($"達到最大嘗試次數 {maxTime}，未找到符合條件的位置，返回 null。");
                        return null;
                    }
                }
            }
        }
    public static List<Vector3Int> GetTilePositionsOfTile(Tilemap tilemap, string name)
    {
        List<Vector3Int> positions = new List<Vector3Int>();

        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (tilemap.HasTile(pos) && tilemap.GetTile(pos).name == name)
            {
                positions.Add(pos);
            }
        }

        return positions;
    }
}
