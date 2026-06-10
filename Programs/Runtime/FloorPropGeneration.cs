using DunGen;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorPropGeneration : PropGeneration<FloorGenerationData>
{
    public FloorPropsGenerationGroup PropsGroup;
    protected override List<FloorGenerationData> Props => PropsGroup.FloorProps;

    protected override void Generate(RandomStream randomStream, Tilemap gftm, int maxWeight, DunGen.Tile tile)
    {
        for (int failCount = 0; failCount < 3; failCount++) // 最多嘗試3次
        {
            var ni = randomStream.Next(0, maxWeight);
            var index = IHasWeight.CalculateIndexOfNearestWeight(Props, ni);
            var fgd = Props[index];

            GameObject newProp = Instantiate(fgd.Object);
            newProp.transform.parent = MapManager.Instance.Root;

            var poses = GenerationUtilities.GetTilePositionsOfTile(gftm, "FloorFlag");
            var pos = RandomUtilities.GetRandom(poses, randomStream);

            newProp.transform.position = gftm.CellToWorld(pos);
            newProp.transform.rotation = Quaternion.Euler(0, 0, (fgd.RotationMode) switch
            {
                RotationMode.Degree15 => randomStream.Next(0, 23) * 15,
                RotationMode.Degree45 => randomStream.Next(0, 7) * 45,
                RotationMode.Degree90 => randomStream.Next(0, 3) * 90,
                _ => randomStream.Next(0, 359),
            });

            Physics2D.SyncTransforms();
            if (!IsValidCollision(newProp, PhysicsUtilities.DefaultAndWall))
            {
                Destroy(newProp);
                continue;
            }

            var sf = newProp.GetComponent<StorageFacility>();
            if (sf)
            {
                sf.OnPlace(tile);
            }

            if (fgd.Unpack)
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
}