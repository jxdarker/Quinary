using Destructible2D;
using FunkyCode;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class MapManager
{
    private void UpdateLight(D2dRect rect)
    {
        var matrix = wall.GetComponent<D2dDestructibleRenderer>().PixelToWorldMatrix;
        var center = matrix.MultiplyPoint(new((rect.MinX + rect.MaxX) / 2, (rect.MinY + rect.MaxY) / 2, 0));

        var wlc2 = wall.GetComponent<D2dWallCollider>();

        foreach (var cell in wlc2.cells)
        {
            foreach (var shape in cell.Shapes)
            {
                var lc = shape.Collider.GetComponent<LightCollider2D>();
                lc.Initialize();
            }
        }

        /*
        var index = wlc2.FindCellIndex(center);

        for (int i =-1;i<=1;i++)Àu¤Æ
        {
            for (int j = -1; j <= 1; j++)
            {
                foreach (var go in wlc2.GetCell(i, j).Shapes)
                {
                    var lc = go.Collider.GetComponent<LightCollider2D>();
                    lc.Initialize();
                }
            }
        }*/

        Light2D.ForceUpdateAll();
    }
}
