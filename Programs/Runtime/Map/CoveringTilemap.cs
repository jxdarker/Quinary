using DunGen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class CoveringTilemap : MonoBehaviour
{
    public static CoveringTilemap Instance;
    public Tilemap tilemap => GetComponent<Tilemap>();
    public List<GameObject> ElectrocutionSources;
    private static readonly Vector2Int[] Directions = {
        new Vector2Int(0, 1),  // 上
        new Vector2Int(1, 0),  // 右
        new Vector2Int(0, -1), // 下
        new Vector2Int(-1, 0)  // 左
    };
    public void Start()
    {
        Instance = this;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PointElectrocutionSource>() != null) ElectrocutionSources.Add(collision.gameObject);
    }
    public void OnTriggerExit2D(Collider2D collision)
    {
        if (ElectrocutionSources.Contains(collision.gameObject)) ElectrocutionSources.Remove(collision.gameObject);
    }
    public void OnTriggerStay2D(Collider2D collision)
    {
        var effectable = collision.gameObject.GetComponent<EffectableEntity>();
        if (effectable != null)
        {
            var eff = effectable.FindEffect(Effect.GetEffect("Electrocution"));
            if (!(eff is EffectInstance inst && inst.duration > 0.5f))
            {
                foreach (var es in ElectrocutionSources)
                {
                    if (ArePointsConnected((Vector2Int)tilemap.WorldToCell(collision.transform.position), (Vector2Int)tilemap.WorldToCell(es.transform.position)))
                    {
                        collision.gameObject.GetComponent<EffectableEntity>().ProlongEffect(Effect.GetEffect("Electrocution"), 1f);
                    }
                }
            }
        }
    }
    // 檢查起點和終點是否連通的主函數
    public bool ArePointsConnected(Vector2Int start, Vector2Int end)
    {
        if (!CanPass(start) || !CanPass(end))
        {
            return false; // 起點或終點不可通行
        }

        // 使用廣度優先搜索來尋找路徑
        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();

            if (current == end)
            {
                return true; // 找到通往終點的路徑
            }

            foreach (var direction in Directions)
            {
                Vector2Int next = current + direction;
                if (!visited.Contains(next) && CanPass(next))
                {
                    queue.Enqueue(next);
                    visited.Add(next);
                }
            }
        }

        return false; // 沒有找到通往終點的路徑
    }
    // 測試點是否可通行的函數
    private bool CanPass(Vector2Int pos)
    {
        TileBase currentTile = tilemap.GetTile((Vector3Int)pos);
        var fluidtile = currentTile as CoveringTile;
        var conductive = fluidtile?.Conductive ?? false;
        return currentTile != null && conductive;
    }
}
