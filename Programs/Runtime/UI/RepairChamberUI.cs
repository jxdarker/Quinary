using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RepairChamberUI : BaseUI
{
    private float MaxRepairTime = 1.0f;
    private float RepairTime;
    public ItemStorageUI InputUI;
    private RepairChamber RepairChamber;
    public bool Repairing;
    public Image Bar;
    public Button RepairButton;
    public Image Ingredient;
    public Image Power;

    void Start()
    {
        RepairChamber = Facility.GetComponent<RepairChamber>();
        InputUI.SetStorage(Facility.GetComponent<StorageFacility>().storage[0]);
        InputUI.UpdateSlots();
        UpdateButton();
        SetRequirementImage();

        Facility.GetComponent<StorageFacility>().storage[0].OnStorageChange += UpdateButton;
    }
    void Update()
    {
        if (Repairing) Bar.fillAmount = RepairTime / MaxRepairTime;
    }
    void FixedUpdate()
    {
        if (Repairing)
        {
            if (RepairTime > 0)
            {
                RepairTime -= Time.fixedDeltaTime;
            }
            else
            {
                Repairing = false;
                UpdateButton();
                SetRequirementImage();
                RepairChamber.OnRepairDone(User.GetComponent<PlayerStatus>());
            }
        }
    }
    void OnDestroy()
    {
        Facility.GetComponent<StorageFacility>().storage[0].OnStorageChange -= UpdateButton;
    }
    public void OnClickRepair()
    {
        var player = User.GetComponent<PlayerStatus>();
        if (RepairChamber.CanRepair(player) && !Repairing)
        {
            RepairChamber.OnRepairStart(player);
            Repairing = true;
            MaxRepairTime = RepairTime = RepairChamber.RepairTime(player);
        }
    }
    public void UpdateButton()
    {
        var player = User.GetComponent<PlayerStatus>();
        RepairButton.gameObject.SetActive(RepairChamber.CanRepair(player));
    }
    public void SetRequirementImage()
    {
        var player = User.GetComponent<PlayerStatus>();
        Ingredient.SetSprite(RepairChamber.GetIngredientImage(player));
        Power.SetSprite(RepairChamber.GetPowerImage(player));
    }
    public override bool CanCloseUI()
    {
        return !Repairing;
    }
}
