using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;
using System;
using Parts;
using TExtended;

public abstract class AbstractEntitySense : SerializedMonoBehaviour
{
    //視覺
    public Sector BaseVisionSector;
    public VisibleType Visible;

    //聽覺
    public int BaseHearingRadius;
    public AudibleType Audible;

    //protected Mesh mesh;
    protected ContactFilter2D filter;

    //private List<RaycastHit2D> _raycastHit2Dlist = new();
    //public HashSet<GameObject> SeenObjects = new();

    protected virtual void Start()
    {
        //mesh = new();
        filter = new() { layerMask = LayerMask.GetMask("Wall", "Door", "VisionCorrection") };
    }
    /*
    public Mesh GetVisionMesh()
    {
        SeenObjects.Clear();
        _raycastHit2Dlist.Clear();

        int rayCount = 720;
        float langle = transform.rotation.eulerAngles.z - (Sector.Angle / 2);
        float rangle = transform.rotation.eulerAngles.z + (Sector.Angle / 2);
        float angle = transform.rotation.eulerAngles.z + (Sector.Angle / 2);
        float angleIncrease = 0.5f;

        Vector3[] vertices = new Vector3[rayCount + 1 + 1];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = transform.position - (gameObject.ObjToDir() * 0.5f).ZeroZ(); //扇形原點

        int vertexIndex = 1;
        int triangleIndex = 0;
        for (int i = 0; i <= rayCount; i++)
        {
            var dir = angle.RotZToDir();
            var dis = angle >= langle ? Sector.Radius : 1;
            Physics2D.Raycast(transform.position, dir, filter, _raycastHit2Dlist, dis);
            SeenObjects.UnionWith(_raycastHit2Dlist.Select(x => x.transform.gameObject));
            vertices[vertexIndex] = GetVertex(_raycastHit2Dlist, transform.position, dir, dis);

            if (i > 0)
            {
                triangles[triangleIndex + 0] = 0;
                triangles[triangleIndex + 1] = vertexIndex - 1;
                triangles[triangleIndex + 2] = vertexIndex;

                triangleIndex += 3;
            }

            vertexIndex++;
            angle -= angleIncrease;
        }


        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 500f);
        return mesh;
    }

    protected Vector3 GetVertex(List<RaycastHit2D> list, Vector2 origin, Vector2 dir, float maxDist)
    {
        var gasmap = MapManager.Instance.gas;
        var wallmap = MapManager.Instance.wall;
        var whatsee = origin + dir * maxDist;

        foreach (var hit in list)
        {
            if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                var hittedtile = wallmap.GetTile(wallmap.WorldToCell(hit.point - 0.1f * hit.normal));
                if (hittedtile == null) continue;
                else whatsee = hit.point - 0.5f * hit.normal;
                break;
            }
            else if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Door") || hit.transform.gameObject.layer == LayerMask.NameToLayer("VisionCorrection"))
            {
                whatsee = hit.point - 0.25f * hit.normal;
                break;
            }
        }

        Vector3 FurtherGas = new();
        float disFromWall = maxDist;

        foreach (var pos in GetLine(origin, whatsee, 2)) //Gas 和真正座標差兩倍
        {
            var tilePos = RectUtils.RoundToNearestPosition(gasmap.WorldToCell(pos));
            if (gasmap.GetTile(tilePos) is GasTile gt && gt.Visibility != 0)
            {
                disFromWall = Mathf.Max(disFromWall - gt.Visibility * 10, 0);
                FurtherGas = pos;
            }
        }

        float disFromGas = Vector2.Distance(FurtherGas, origin);
        var disOfObj = Vector2.Distance(whatsee, origin);

        if (disFromGas > disFromWall && disOfObj > disFromGas)
        {
            return FurtherGas;
        }
        else if (disFromWall > disFromGas && disOfObj > disFromWall)
        {
            return origin + dir * disFromWall;
        }
        else
        {
            return whatsee;
        }
    }
    private static List<Vector3> GetLine(Vector3 start, Vector3 destination, int Scale)
    {
        var distance = Mathf.Max(Mathf.Abs(destination.x - start.x), Mathf.Abs(destination.y - start.y));

        var line = new List<Vector3>();

        for (int i = 0; i <= distance * Scale; i++)
        {
            var lerpedVector = Vector3.Lerp(start, destination, i / (float)distance / Scale);
            line.Add(lerpedVector);
        }

        return line;
    }
    private static Vector2 GetDirectionVector(Vector2 origin, Vector2 target)
    {
        Vector2 direction = target - origin;
        // 計算角度（弧度轉角度，並且處理範圍在 0 到 360 度）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0)
        {
            angle += 360;
        }

        // 使用模式比對來根據角度輸出方位
        return angle switch
        {
            >= 45 and < 135 => Vector2.up,
            >= 135 and < 225 => Vector2.left,
            >= 225 and < 315 => Vector2.down,
            _ => Vector2.right,
        };
    }*/

    public float GetVisionRadius()
    {
        var ee = GetComponent<EffectableEntity>();
        if (ee)
        {
            return ee.HasEffect("Blind") ? 0 : BaseVisionSector.Radius;
        }
        else
        {
            return BaseVisionSector.Radius;
        }
    }
    public float GetVisionAngle()
    {
        return BaseVisionSector.Angle;
    }
    public float GetHearingRadius()
    {
        return BaseHearingRadius;
    }
}
