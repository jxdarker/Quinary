using DunGen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine.Tilemaps;
using TExtended;
using System;

public class WallPropGeneration : PropGeneration<WallGenerationData>
{
    public WallPropsGenerationGroup PropsGroup;
    protected override List<WallGenerationData> Props => PropsGroup.WallProps;
    protected override void Generate(RandomStream randomStream, Tilemap gftm, int maxWeight, DunGen.Tile tile)
    {
        for (int failCount = 0; failCount < 3; failCount++) // 最多嘗試3次
        {
            var ni = randomStream.Next(0, maxWeight);
            var index = IHasWeight.CalculateIndexOfNearestWeight(Props, ni);
            var wgd = Props[index];
            GameObject newProp = Instantiate(wgd.Object, MapManager.Instance.Root);
            var poses = GenerationUtilities.GetTilePositionsOfTile(gftm, "WallFlag");
            var pos = RandomUtilities.GetRandom(poses, randomStream);
            var cwpos = gftm.CellToWorld(pos) + AngleUtilities.RoundToNearest90(tile.transform.rotation.eulerAngles.z) switch
            {
                90 => new Vector3(-0.5f, 0.5f, 0),
                180 => new Vector3(-0.5f, -0.5f, 0),
                270 => new Vector3(0.5f, -0.5f, 0),
                _ => new Vector3(0.5f, 0.5f, 0)
            };

            if (!CheckWidth(newProp.transform.rotation.eulerAngles, cwpos, gftm, wgd) || !IsValidCollision(newProp, PhysicsUtilities.Default))
            {
                Destroy(newProp);
                continue;
            }

            SetRotationAndPosition(newProp, cwpos);

            if (wgd.Unpack)
            {
                Transform parentE = newProp.transform.parent;

                while (newProp.transform.childCount > 0)
                {
                    newProp.transform.GetChild(0).parent = parentE;
                }
                Destroy(newProp.gameObject);
            }

            break; // 成功生成，跳出while循環
        }
    }
    private bool CheckWidth(Vector3 rotation, Vector3 cwpos, Tilemap gftm, WallGenerationData wgd)
    {
        float halfHeight = wgd.Offset;

        Vector3 checkDirection = Vector3.right;
        if (rotation.z == 90 || rotation.z == 270)
        {
            checkDirection = Vector3.up;
        }

        int checkPoints = Mathf.CeilToInt(halfHeight * 2 / 1f);
        float step = halfHeight * 2 / checkPoints;

        // 從最低點開始檢測到最高點
        for (float offset = -halfHeight; offset <= halfHeight; offset += step)
        {
            Vector3 checkPos = cwpos + checkDirection * offset;
            Vector3Int cellPos = gftm.WorldToCell(checkPos);

            if (gftm.GetTile(cellPos)?.name != "WallFlag") return false;
        }

        return true;
    }

    private void SetRotationAndPosition(GameObject newProp, Vector3 cwpos)
    {
        var wall = MapManager.Instance.wall;
        var bc = newProp.GetComponents<BoxCollider2D>().FirstOrDefault(x => !x.isTrigger);
        var cc = newProp.GetComponents<CircleCollider2D>().FirstOrDefault(x => !x.isTrigger);

        float fix = 0;
        if (bc)
        {
            fix = -bc.offset.x + bc.size.x / 2;
        }
        else if (cc)
        {
            fix = -cc.offset.x + cc.radius;
        }
        if (wall.GetTile(wall.WorldToCell(cwpos) + Vector3Int.up) != null)
        {
            newProp.transform.rotation = Quaternion.Euler(0, 0, 270);
            newProp.transform.position = cwpos + new Vector3(0, -fix + 0.5f);
        }
        else if (wall.GetTile(wall.WorldToCell(cwpos) + Vector3Int.down) != null)
        {
            newProp.transform.rotation = Quaternion.Euler(0, 0, 90);
            newProp.transform.position = cwpos + new Vector3(0, fix - 0.5f);
        }
        else if (wall.GetTile(wall.WorldToCell(cwpos) + Vector3Int.right) != null)
        {
            newProp.transform.rotation = Quaternion.Euler(0, 0, 180);
            newProp.transform.position = cwpos + new Vector3(-fix + 0.5f, 0);
        }
        else if (wall.GetTile(wall.WorldToCell(cwpos) + Vector3Int.left) != null)
        {
            newProp.transform.rotation = Quaternion.Euler(0, 0, 0);
            newProp.transform.position = cwpos + new Vector3(fix - 0.5f, 0);
        }
    }
}