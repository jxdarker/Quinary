using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Dungeon Series")]
public class DungeonSeries : SerializedScriptableObject
{
    public List<LevelInfo> LevelInfos;
    public List<GameObject> Bosses;
    public List<DropLootTable> BossLoots;
}
