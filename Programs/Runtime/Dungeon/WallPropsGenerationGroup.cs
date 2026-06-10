using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "OWP/WallPropsGenerationGroup")]
public class WallPropsGenerationGroup : SerializedScriptableObject
{
    [TableList]
    public List<WallGenerationData> WallProps = new();
}

[Serializable]
public struct WallGenerationData : IHasWeight
{
    [AssetsOnly]
    public GameObject Object;
    public float Offset;
    public int Weight;
    public bool OnlyOne;
    public bool Unpack;
    public int GetWeight() => Weight;
}