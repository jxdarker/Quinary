using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorTilemapMergee : MonoBehaviour
{
    void Start()
    {
        MergeToTilemap();
        Destroy(gameObject);
    }
    protected virtual void MergeToTilemap()
    {
        var toFloor = MapManager.Instance.floor;
        var fromFloor = GetComponent<Tilemap>();
        var bounds = fromFloor.cellBounds;
        int angle = AngleUtilities.RoundToNearest90(gameObject.ObjToRotZ()); //拼地牢的時候可能出現179.9999

        //旋轉Bounds
        var rotated = RotateBounds(bounds, angle);
        //位移Bounds
        var shifted = ShiftBounds(rotated, (Vector2Int)transform.position.RoundToInt());

        //旋轉Tiles
        var tiles = RotateArray(fromFloor.GetTilesBlock(bounds), bounds.size.y, bounds.size.x, angle);

        toFloor.SetTilesBlock(shifted, tiles);
    }
    protected BoundsInt ShiftBounds(BoundsInt bounds, Vector2Int offset)
    {
        BoundsInt transformedBounds = new BoundsInt();

        Vector3Int min = bounds.min;
        Vector3Int max = bounds.max;

        transformedBounds.SetMinMax(new Vector3Int(min.x, min.y, min.z) + offset.ZeroZ(), new Vector3Int(max.x, max.y, max.z) + offset.ZeroZ());

        return transformedBounds;
    }

    protected BoundsInt RotateBounds(BoundsInt bounds, int rotation)
    {
        if (rotation < 0)
        {
            rotation += 360;
        }

        rotation = rotation % 360;

        if (rotation == 0)
        {
            return bounds;
        }

        Vector3Int min = bounds.min;
        Vector3Int max = bounds.max;

        BoundsInt rotatedBounds = new BoundsInt();

        if (rotation == 90)
        {
            rotatedBounds.SetMinMax(new Vector3Int(-max.y, min.x, min.z), new Vector3Int(-min.y, max.x, max.z));
        }
        else if (rotation == 180)
        {
            rotatedBounds.SetMinMax(new Vector3Int(-max.x, -max.y, min.z), new Vector3Int(-min.x, -min.y, max.z));
        }
        else if (rotation == 270)
        {
             rotatedBounds.SetMinMax(new Vector3Int(min.y, -max.x, min.z), new Vector3Int(max.y, -min.x, max.z));
        }

        return rotatedBounds;
    }


    protected TileBase[,] ConvertTo2DArray(TileBase[] array, int rows, int cols)
    {
        TileBase[,] result = new TileBase[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = array[i * cols + j];
            }
        }
        return result;
    }

    protected TileBase[] ConvertTo1DArray(TileBase[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        TileBase[] result = new TileBase[rows * cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i * cols + j] = array[i, j];
            }
        }
        return result;
    }

    protected TileBase[,] Rotate90(TileBase[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        TileBase[,] result = new TileBase[cols, rows];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[j, rows - 1 - i] = array[i, j];
            }
        }
        return result;
    }
    protected TileBase[,] Rotate180(TileBase[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        TileBase[,] result = new TileBase[rows, cols];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[rows - 1 - i, cols - 1 - j] = array[i, j];
            }
        }
        return result;
    }
    protected TileBase[,] Rotate270(TileBase[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        TileBase[,] result = new TileBase[cols, rows];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[cols - 1 - j, i] = array[i, j];
            }
        }
        return result;
    }
    protected TileBase[] RotateArray(TileBase[] array, int rows, int cols, int rotation)
    {
        TileBase[,] twoDArray = ConvertTo2DArray(array, rows, cols);
        TileBase[,] rotatedArray;

        switch (rotation)
        {
            case 90:
                rotatedArray = Rotate90(twoDArray);
                break;
            case 180:
                rotatedArray = Rotate180(twoDArray);
                break;
            case 270:
                rotatedArray = Rotate270(twoDArray);
                break;
            default:
                rotatedArray = twoDArray;
                break;
        }
        return ConvertTo1DArray(rotatedArray);
    }
}
