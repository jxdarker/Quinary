using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterDefinition : SerializedScriptableObject
{
    [AssetSelector(Paths = "Assets/Quinary/Prefab/Player")]
    public Sprite Icon;
    public GameObject Prefab;
    [Range(1, 5)]
    public int Difficulty = 1;
    public DamageDebuffEntityType Type;
}
