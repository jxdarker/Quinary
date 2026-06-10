using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class GameManager
{
    public DungeonSaveData SaveData;
    /*
     * ¦sÀÉ
     */
    public static void CreateDungeonSavedFile(CharacterDefinition Character)
    {
        string name = "Dungeon";
        int integer = 0;
        while (true)
        {
            if (!ES3.FileExists(GetSaveLocationName(name + integer)))
            {
                CreateDungeonSavedFile(name + integer, Character);
                break;
            }
            else integer++;
        }
    }
    public static void CreateDungeonSavedFile(string name, CharacterDefinition Character)
    {
        Instance.CurrentSaveName = name;
        Instance.SaveData = new DungeonSaveData() { Seed = Random.Range(int.MinValue, int.MaxValue), Character = Character, CurrentLevel = 0, BossList = new int[0]};
    }
    public static void DeleteDungeonSavedFile(string name)
    {
        ES3.DeleteFile(GetSaveLocationName(name));
    }
    public static void ClearCurrentCache()
    {
        ES3.DeleteFile(GetCurrentSaveLocationName(), settings);
    }
    public void SaveDungeonSavedFile(string name)
    {
        ES3.Save("DungeonData", SaveData, GetSaveLocationName(name), settings);
        ES3.Save("Player", Player, GetSaveLocationName(name), settings);
        ES3.StoreCachedFile(GetSaveLocationName(name));
    }
    public static void LoadDungeonSavedFile(string name)
    {
        Instance.CurrentSaveName = name;
        ES3.CacheFile(GetSaveLocationName(name));
    }
    public string[] GetAllSaves()
    {
        return ES3.DirectoryExists(Path) ? ES3.GetFiles(Path) : new string[0];
    }
    public static string GetCurrentSaveLocationName() => GetSaveLocationName(Instance.CurrentSaveName);
    public static string GetSaveLocationName(string savename) => (Path + savename + ".es3");
}
