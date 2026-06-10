using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "OWP/FloorPropsGenerationGroup")]
public class FloorPropsGenerationGroup : SerializedScriptableObject
{
    [TableList]
    public List<FloorGenerationData> FloorProps = new();
}

[Serializable]
public struct FloorGenerationData : IHasWeight
{
    [AssetsOnly]
    public GameObject Object;
    public int Weight;
    public RotationMode RotationMode;
    public bool OnlyOne;
    public bool Unpack;
    public int GetWeight() => Weight;

}
public enum RotationMode
{
    Any,
    Degree15,
    Degree45,
    Degree90
}
