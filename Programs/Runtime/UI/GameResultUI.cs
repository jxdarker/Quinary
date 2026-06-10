using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameResultUI : BaseUI
{
    public override bool CanCloseUI()
    {
        return false;
    }
    public void LoadTitleScreen()
    {
        GameManager.Instance.LoadTitleScreen();
    }
}
