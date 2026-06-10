using DunGen.Graph;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Info")]
public class LevelInfo : SerializedScriptableObject
{
    public bool ShouldGenerateDungeon = true;
    [HideIf("@!ShouldGenerateDungeon")]
    public DungeonFlow DungeonFlow;
    [AssetsOnly, HideIf("@ShouldGenerateDungeon")]
    public GameObject Map;
    public int MaxEnemyAmount;
    public int InitialEnemyAmount;
    public float SpawnCooldown;
    public List<SpawnEntry> SpawnInfos;
    public int TrapAmountMedian;
    public List<TrapEntry> TrapInfos;
    public AudioClip Music;
    public bool GenerateTreasure;
    public Sprite Background;
}
