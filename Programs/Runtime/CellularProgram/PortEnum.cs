using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PortEnum
{
    Self,
    Up,
    Down,
    Left,
    Right
}
public static class PortEnumExtension
{
    public static Vector2Int ToVector(this PortEnum port)
    {
        return port switch
        {
            PortEnum.Up => Vector2Int.up,
            PortEnum.Down => Vector2Int.down,
            PortEnum.Left => Vector2Int.left,
            PortEnum.Right => Vector2Int.right,
            _ => Vector2Int.zero
        };
    }
}