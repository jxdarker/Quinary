using Patterns;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//只作為參數使用
public struct PatternInfo
{
    public Pattern Pattern;
    public Vector2Int Pos;

    public PatternInfo(Pattern Pattern, Vector2Int Pos)
    {
        this.Pattern = Pattern;
        this.Pos = Pos;
    }
}