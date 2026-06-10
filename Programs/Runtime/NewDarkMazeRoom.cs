using DunGen;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class NewDarkMazeRoom : TreasureGeneration
{
    public Tilemap wallTilemap; // Tilemap 组件
    public Tilemap generationFlagTilemap; // Tilemap 组件
    public TileBase wallTile; // 用于墙壁的 Tile

    public List<Vector3Int> possibleStartPoints; // 所有可能的起点
    public int minPathLength = 10; // 最小路径长度
    public int maxPathLength = 50; // 最大路径长度

    private Vector3Int[] FourDirections = new Vector3Int[]
    {
        Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right
    };

    public override void Process(RandomStream randomStream)
    {
        var positions = GenerationUtilities.GetTilePositionsOfTile(generationFlagTilemap, "TreasureFlag");

        if (wallTilemap == null || generationFlagTilemap == null || wallTile == null || possibleStartPoints.Count == 0)
        {
            Debug.LogError("请确保所有参数已正确设置！");
            return;
        }

        // 初始化所有區域為牆壁
        InitializeTilemap(positions);

        GenerateMaze(positions);

        var treasurepos = GenerationUtilities.SelectRandomPos(positions, x => wallTilemap.GetTile(x) == null);

        if (Table) ItemFacility.CreateGameObject(Table.Get(), wallTilemap.CellToWorld(treasurepos.Value), MapManager.Instance.Root);
    }

    void InitializeTilemap(List<Vector3Int> flags)
    {
        foreach (var pos in flags)
        {
            wallTilemap.SetTile(pos, wallTile);
        }
    }
    void GenerateMaze(List<Vector3Int> flags)
    {
        // 随机选择一个起点
        Vector3Int startPoint = possibleStartPoints[Random.Range(0, possibleStartPoints.Count)];
        Stack<Vector3Int> stack = new Stack<Vector3Int>();
        stack.Push(startPoint);

        int pathLength = 0;
        int maxLength = Random.Range(minPathLength, maxPathLength);

        while (stack.Count > 0 && pathLength < maxLength)
        {
            Vector3Int current = stack.Pop();

            // 检查是否为有效点
            if (!flags.Contains(current)) continue;

            // 标记当前点为路径
            wallTilemap.SetTile(current, null);
            pathLength++;

            // 随机打乱方向
            ShuffleDirections();

            // 将相邻的点加入栈
            foreach (Vector3Int dir in FourDirections)
            {
                Vector3Int neighbor = current + dir * 2; // 跳过一个单元，移除中间的墙
                if (flags.Contains(neighbor))
                {
                    // 移除墙
                    Vector3Int wall = current + dir;
                    wallTilemap.SetTile(wall, null);

                    stack.Push(neighbor);
                }
            }
        }

        Debug.Log($"迷宫生成完成！路径长度：{pathLength}");
    }
    void ShuffleDirections()
    {
        for (int i = 0; i < FourDirections.Length; i++)
        {
            int randomIndex = Random.Range(i, FourDirections.Length);
            (FourDirections[i], FourDirections[randomIndex]) = (FourDirections[randomIndex], FourDirections[i]);
        }
    }
    void OnDrawGizmos()
    {
        if (possibleStartPoints == null || possibleStartPoints.Count == 0)
            return;

        // 設定 Gizmos 顏色
        Gizmos.color = Color.green;

        foreach (Vector3Int cellPosition in possibleStartPoints)
        {
            // 將格子坐標轉換為世界坐標
            Vector3 worldPosition = wallTilemap.CellToWorld(cellPosition);

            // 在世界空間中繪製一個小立方體
            Gizmos.DrawCube(worldPosition + wallTilemap.tileAnchor, Vector3.one * 0.5f);
        }
    }
}
