using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.UI;

public partial class PlayerHUD : SerializedMonoBehaviour
{
    public static PlayerHUD Instance;
    //Player
    public Transform PlayerDamageBar;
    public Transform PlayerPowerBar;
    public Transform PlayerFuelBar;

    //ProgressAction
    public Transform ProgressBar;

    //Reticle
    public Image Reticle;
    public EffectHUD EffectHUD;
    private GameObject _player => GameManager.Instance.Player;
    private PlayerInventory _inv => _player.GetComponent<PlayerInventory>();

    public Transform Notifications;
    public MMF_Player NotificationFeedback;
    public void Start()
    {
        if (!Instance)
        {
            Instance = this;

            _player.GetComponent<PlayerStatus>().OnPowerUpdate += UpdatePlayerBar;
            _player.GetComponent<PlayerStatus>().OnFuelUpdate += UpdatePlayerBar;
            _player.GetComponent<HealthEntity>().OnHealthUpdate += UpdatePlayerBar;
            _player.GetComponent<PlayerInventory>().MainStorage.OnStorageChange += UpdateHand;
            _player.GetComponent<PlayerInventory>().OnInventoryChange += UpdateHand;
            _player.GetComponent<PlayerInventory>().OnInventoryChange += UpdateFeet;
            _player.GetComponent<ActionEntity>().OnStartProgressAction += () => ProgressBar.gameObject.SetActive(true);
            _player.GetComponent<ActionEntity>().OnTickProgressAction += x => ProgressBar.GetChild(1).GetComponent<Image>().fillAmount = x;
            _player.GetComponent<ActionEntity>().OnEndProgressAction += () => ProgressBar.gameObject.SetActive(false);
            _player.GetComponent<EffectableEntity>().OnEffectsChange += EffectHUD.UpdateEffect;
        }
        UpdateHand();
        UpdateFeet();
    }
    public virtual void UpdatePlayerBar()
    {
        var health = _player.GetComponent<HealthEntity>();
        var status = _player.GetComponent<PlayerStatus>();
        PlayerDamageBar.GetChild(1).GetComponent<Image>().fillAmount = health.Health / (float)health.MaximumHealth;
        PlayerPowerBar.GetChild(1).GetComponent<Image>().fillAmount = status.Power / (float)status.MaximumPower;
        PlayerFuelBar.GetChild(1).GetComponent<Image>().fillAmount = status.Fuel / (float)status.MaximumFuel;
    }
    public void EnableHUD()
    {
        OlfactionRoot.gameObject.SetActive(true);
        MainHandRoot.gameObject.SetActive(true);
        OffHandRoot.gameObject.SetActive(true);
        FeetRoot.gameObject.SetActive(true);
        EffectHUD.gameObject.SetActive(true);
    }
    public void DisableHUD()
    {
        OlfactionRoot.gameObject.SetActive(false);
        MainHandRoot.gameObject.SetActive(false);
        OffHandRoot.gameObject.SetActive(false);
        FeetRoot.gameObject.SetActive(false);
        EffectHUD.gameObject.SetActive(false);
    }
    public void NotificationException(string info, string component, string pos, string type)
    {
        var Notification = Instantiate(Addressables.LoadAssetAsync<GameObject>("UI/Notification/Exception").WaitForCompletion(), Notifications);
        Notification.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = info;
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["component"] as StringVariable).Value = component ?? "";
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["pos"] as StringVariable).Value = pos ?? "";
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["type"] as StringVariable).Value = type ?? "";
        NotificationFeedback.PlayFeedbacks();
    }
    public void NotificationSoldItem(string item, string price)
    {
        var Notification = Instantiate(Addressables.LoadAssetAsync<GameObject>("UI/Notification/SoldItem").WaitForCompletion(), Notifications);
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["stack"] as LocalizedString).TableReference = "ItemName";
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["stack"] as LocalizedString).TableEntryReference = item;
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["price"] as StringVariable).Value = price + "SC";
        NotificationFeedback.PlayFeedbacks();
    }
    public void NotificationTGSoldItem(string item, string price)
    {
        var Notification = Instantiate(Addressables.LoadAssetAsync<GameObject>("UI/Notification/TGSoldItem").WaitForCompletion(), Notifications);
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["stack"] as LocalizedString).TableReference = "ItemName";
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["stack"] as LocalizedString).TableEntryReference = item;
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["price"] as StringVariable).Value = price + "SC";
        NotificationFeedback.PlayFeedbacks();
    }
    public void NotificationControlMissing(string entity)
    {
        var Notification = Instantiate(Addressables.LoadAssetAsync<GameObject>("UI/Notification/ControlMissing").WaitForCompletion(), Notifications);
        Notification.GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = "EntityName";
        (Notification.GetComponent<LocalizeStringEvent>().StringReference["entity"] as StringVariable).Value = entity ?? "";
        NotificationFeedback.PlayFeedbacks();
    }
}
