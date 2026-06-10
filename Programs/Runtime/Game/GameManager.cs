using ItemTags;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using MoreMountains.Tools;
using UnityEngine.Tilemaps;
using Destructible2D;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using static MoreMountains.Tools.MMSoundManager;
using UnityEngine.InputSystem;

public partial class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject Player;
    public Canvas UICanvas;
    public GameObject OpeningGui;
    public string CurrentSaveName;
    private static string Path = "Saves/";
    public static ES3Settings settings;
    void Start()
    {
        settings = new(ES3.Location.Cache);
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //Debug.Log("debug",gameObject);
        if (this != Instance && Instance != null) Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); //這行說null?太詭異了吧
        }

        if (scene.name == "TitleScene") //標題
        {
            UICanvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        }
        else //地牢
        {
            UICanvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        }
    }
    public void SetItemStackCooldown(ItemStack stack, float time)
    {
        var tag = new CooldownTag();
        stack.tags.Add(tag);
        StartCoroutine(CooldownCountdown(stack, tag, time));
    }
    public IEnumerator CooldownCountdown(ItemStack stack, CooldownTag tag, float time)
    {
        yield return new WaitForSeconds(time);
        stack.tags.Remove(tag);
        yield break;
    }
    public static void OnWin() => Instance.onWin();
    public void onWin()
    {
        if (OpeningGui != null && OpeningGui.name != "DiedInfo") CloseGui();
        OpenGui("WinInfo");
        var clip = Addressables.LoadAssetAsync<AudioClip>("TurboController").WaitForCompletion();
        SetMusic(clip);
    }
    public void OnDied()
    {
        if (OpeningGui != null && OpeningGui.name != "WinInfo") CloseGui();
        OpenGui("DiedInfo");
        var clip = Addressables.LoadAssetAsync<AudioClip>("OptionSelect").WaitForCompletion();
        SetMusic(clip);
        ClearCurrentCache();
        DeleteDungeonSavedFile(Instance.CurrentSaveName);
    }
    public void SetLanguage(int index)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
    }
    public void LoadTutorialCorridor()
    {
        SceneManager.LoadScene("TutorialCorridor");
        SetMusic(Addressables.LoadAssetAsync<AudioClip>("Energy").WaitForCompletion());
    }
    public void LoadDungeonScene()
    {
        OpenGui("SelectSaves");
    }
    public void SaveAndLoadTitleScreen()
    {
        LoadTitleScreen();
    }
    public void LoadTitleScreen()
    {
        UnloadPlayer();
        SceneManager.LoadScene("TitleScene");
        SetMusic(Addressables.LoadAssetAsync<AudioClip>("StateOfIntersecting").WaitForCompletion());
    }
    public void LoadPlayer()
    {
        Player.GetComponent<HealthEntity>().OnDead += OnDied;
    }
    public void UnloadPlayer()
    {
        if (Player) Player.GetComponent<HealthEntity>().OnDead -= OnDied;
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    /*
     * GUI
     */
    public void OpenGui(string name, GameObject User = null, GameObject Facility = null)
    {
        if (!OpeningGui)
        {
            var gui = Addressables.LoadAssetAsync<GameObject>("UI/" + name).WaitForCompletion();
            OpeningGui = Instantiate(gui, UICanvas.transform);
            if (User != null) OpeningGui.GetComponent<BaseUI>().User = Player;
            if (Facility != null) OpeningGui.GetComponent<BaseUI>().Facility = Facility;
            OpeningGui.name = gui.name;
            if (Player && Player.GetComponent<PlayerInput>().isActiveAndEnabled)
            {
                MakePlayerInputEnd();
                Player.GetComponent<PlayerInput>().SwitchCurrentActionMap("UI");
            }
        }
    }
    public void CloseGui()
    {
        if (OpeningGui)
        {
            var bui = OpeningGui.GetComponent<BaseUI>();
            bui?.OnCloseUI(bui.User);
            Destroy(OpeningGui);
            OpeningGui = null;
            if (Player && Player.GetComponent<PlayerInput>().isActiveAndEnabled)
            {
                Player.GetComponent<PlayerInput>().SwitchCurrentActionMap("Map");
            }
        }
    }
    public void SwitchGui(string name)
    {
        GameObject User = OpeningGui.GetComponent<BaseUI>().User;
        GameObject Facility = OpeningGui.GetComponent<BaseUI>().Facility;
        CloseGui();
        OpenGui(name, User, Facility);
    }
    private void MakePlayerInputEnd()
    {
        var pi = Player.GetComponent<PlayerInputEntity>();
        var pinv = Player.GetComponent<PlayerInventory>();
        pi.MovingDirection = Vector2.zero;
        pinv._nowMainHolding = false;
        pinv._nowOffHolding = false;
    }
    /*
     * 音樂
     */
    public void SetSound(float f)
    {
        var sm = GetComponent<MMSoundManager>();
        sm.SetVolumeSfx(f);
    }
    public float GetSound()
    {
        var sm = GetComponent<MMSoundManager>();
        return sm.GetTrackVolume(MMSoundManagerTracks.Sfx, false);
    }
    public void SetMusic(float f)
    {
        var sm = GetComponent<MMSoundManager>();
        sm.SetVolumeMusic(f);
    }
    public float GetMusic()
    {
        var sm = GetComponent<MMSoundManager>();
        return sm.GetTrackVolume(MMSoundManagerTracks.Music, false);
    }
    public void SetMusic(AudioClip Sound)
    {
        if (Sound == GetComponent<AudioSource>().clip) return;
        GetComponent<AudioSource>().Stop();
        GetComponent<AudioSource>().clip = Sound;
        GetComponent<AudioSource>().Play();
    }
    /*
     * 對話
     */
    public bool CanInput()
    {
        return Instance.OpeningGui != null;
    }
}
