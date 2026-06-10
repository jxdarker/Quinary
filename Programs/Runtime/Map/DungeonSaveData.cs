using UnityEngine;
using System.Linq;
using System;

[Serializable]
public struct DungeonSaveData
{
    public int Seed;
    public int CurrentLevel;
    public int MaxLevel;
    public CharacterDefinition Character;
    public int[] BossList;
    public IIdentifiable[] IdentifiedItem;

    public void SwitchLevel(int NewLevel)
    {
        CurrentLevel = NewLevel;
        if (CurrentLevel > MaxLevel) MaxLevel = CurrentLevel;
    }
    public void AddNewBoss(int NewBossIndex)
    {
        BossList = BossList.Append(NewBossIndex).ToArray();
    }
    public void AddNewIdentifiedItem(IIdentifiable NewItem)
    {
        IdentifiedItem = IdentifiedItem.Append(NewItem).ToArray();
    }
}
