using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;

public class TitleScreen : MonoBehaviour
{
    public void SetLanguage(int index)
    {
        GameManager.Instance.SetLanguage(index);
    }
    public void LoadTutorialCorridor()
    {
        GameManager.Instance.LoadTutorialCorridor();
    }
    public void LoadDungeon()
    {
        GameManager.Instance.LoadDungeonScene();
    }
    public void ExitGame()
    {
        GameManager.Instance.ExitGame();
    }
    public void OpenGui(string name)
    {
        GameManager.Instance.OpenGui(name);
    }
    public void OnClose(InputValue context)
    {
        GameManager.Instance.CloseGui();
    }
}
