using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingUI : BaseUI
{
    public Slider MusicSlider;
    public Slider SoundSlider;
    void Start()
    {
        MusicSlider.value = GameManager.Instance.GetMusic();
        SoundSlider.value = GameManager.Instance.GetSound();
    }
    public void BackToTitleScreen()
    {
        GameManager.Instance.CloseGui();
        MapManager.Instance.SaveCurrentLevel();
        GameManager.Instance.SaveDungeonSavedFile(GameManager.Instance.CurrentSaveName);
        GameManager.ClearCurrentCache();
        GameManager.Instance.LoadTitleScreen();
    }
    public void ExitGame()
    {
        GameManager.Instance.CloseGui();
        MapManager.Instance.SaveCurrentLevel();
        GameManager.Instance.SaveDungeonSavedFile(GameManager.Instance.CurrentSaveName);
        GameManager.ClearCurrentCache();
        GameManager.Instance.ExitGame();
    }
    public void Sound(float value)
    {
        GameManager.Instance.SetSound(value);
    }
    public void Music(float value)
    {
        GameManager.Instance.SetMusic(value);
    }
    public override void OnCloseUI(GameObject player)
    {
        GameManager.Instance.GetComponent<MMSoundManager>().SaveSettings();
        base.OnCloseUI(player);
    }
}
