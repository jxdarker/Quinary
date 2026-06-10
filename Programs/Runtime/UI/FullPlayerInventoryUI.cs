using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullPlayerInventoryUI : BaseUI, ICraftStation
{
    public GameObject Assembling;
    public GameObject Modification;
    public GameObject FullInventory;
    public PlayerInventoryUI PlayerInventoryUI;
    public PlayerInventory inventory;

    public ItemStorageUI ContainerStorageUI;

    public GameObject ItemInfo;
    public ItemStorage TempInputStorage;
    public ItemStorage TempOutputStorage;
    public void Start()
    {
        inventory = GameManager.Instance.Player.GetComponent<PlayerInventory>();
        Assembling.GetComponent<AssemblingTableUI>().InputStorage = TempInputStorage;
        Assembling.GetComponent<AssemblingTableUI>().OutputStorage = TempOutputStorage;
        Modification.GetComponent<LatheUI>().InputStorage = TempInputStorage;
        Modification.GetComponent<LatheUI>().ItemStorage = TempOutputStorage;
        OnClose += ReturnItemToPlayer;
        ContainerStorageUI.SetStorage(inventory.ContainerStorage);
        ContainerStorageUI.storage.OnStorageChange += UpdateButtonsAndCloseMainUI;
    }
    private void OnDestroy()
    {
        ContainerStorageUI.storage.OnStorageChange -= UpdateButtonsAndCloseMainUI;
    }
    public ItemStorage GetStorage(int index)
    {
        return index switch
        {
            0 => TempInputStorage,
            1 => TempOutputStorage,
            _ => null
        };
    }

    public void SwitchAssembling()
    {
        //ClientController.Instance.CloseGui();
        //ClientController.Instance.OpenGui("FullInventory/AssemblingTable");
        Assembling.SetActive(true);
        Modification.SetActive(false);
        FullInventory.SetActive(false);
        ItemInfo.SetActive(false);
    }
    public void SwitchModification()
    {
        //ClientController.Instance.CloseGui();
        //ClientController.Instance.OpenGui("FullInventory/Lathe");
        Assembling.SetActive(false);
        Modification.SetActive(true);
        FullInventory.SetActive(false);
        ItemInfo.SetActive(false);
    }
    public void SwitchBack()
    {
        //ClientController.Instance.CloseGui();
        //ClientController.Instance.OpenGui("FullInventory/Lathe");
        Assembling.SetActive(false);
        Modification.SetActive(false);
        FullInventory.SetActive(true);
        ItemInfo.SetActive(true);
    }
    private void ReturnItemToPlayer(GameObject player)
    {
        for (int i = 0; i < 4; i++)
        {
            var item = TempOutputStorage.Items[0, i];
            if (item != null && !player.GetComponent<PlayerInventory>().AddItem(item))
            {
                //Drop Item
            }
        }
        for (int i = 0;i < 4;i++)
        {
            var item = TempInputStorage.Items[0, i];
            if (item != null && !player.GetComponent<PlayerInventory>().AddItem(item))
            {
                //Drop Item
            }
        }
    }
    public void UpdateButtonsAndCloseMainUI()
    {
        PlayerInventoryUI.UpdateButtons();
        PlayerInventoryUI.SwitchSubInventory(-1);
    }
}
