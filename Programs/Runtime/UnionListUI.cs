using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnionListUI : MonoBehaviour
{
    public void Initialize(Dictionary<SpecifiedColor, Union> Unions)
    {
        for (int i = 0;i < 8;i++)
        {
            var color = (SpecifiedColor)i;
            transform.GetChild(i).GetComponent<UnionUI>().Initialize(Unions[color]);
        }
    }
}
