using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInventoryUI : MonoBehaviour
{
    public PlayerInventory inventory;

    public ItemStorageUI SubStorageUI;

    public Transform SubStorageInventory;
    public List<GameObject> SubInventoryButtons;

    private void Start()
    {
        inventory = GameManager.Instance.Player.GetComponent<PlayerInventory>();
        SubStorageUI.SetStorage(inventory.MainStorage);

        UpdateButtons();
    }
    public void UpdateButtons()
    {
        for (int i = 0; i < 4; i++)
        {
            SubInventoryButtons[i].SetActive(inventory.ContainerStorage.Items[0, i] != null);
        }
    }
    /*
     * ¼s¼½
     */
    public void SwitchSubInventory(int i)
    {
        if (i == -1)
        {
            SubStorageUI.SetStorage(inventory.MainStorage);
        }
        else
        {
            var si = inventory.ContainerStorage.Items[0, i];
            if (si != null)
            {
                SubStorageUI.SetStorage(si.definition.GetItemStorage(si));
            }
        }
    }

}
