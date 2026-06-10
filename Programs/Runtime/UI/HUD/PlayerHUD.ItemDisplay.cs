using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class PlayerHUD
{
    public Transform UsingFeetMorph;
    public Transform StandbyFeetMorph;

    //Left
    public Transform MainDamageBar;
    public Transform MainPowerBar;
    public Transform MainFuelBar;
    public Transform MainUseObject;
    public Transform StandbyHandMorph;
    public Transform MainQuickSlot;
    public Transform Mode;

    //Right
    public Transform OffDamageBar;
    public Transform OffPowerBar;
    public Transform OffFuelBar;
    public Transform OffUseObject;
    public Transform OffQuickSlot;

    //OnEnableDisable
    public Transform OlfactionRoot;
    public Transform MainHandRoot;
    public Transform OffHandRoot;
    public Transform FeetRoot;

    public virtual void UpdateMainBar()
    {
        UpdateBar(_inv.MainHoldingItem, MainDamageBar, MainPowerBar, MainFuelBar, ShouldDisplayItem(Hand.MainHand));
    }
    public virtual void UpdateOffBar()
    {
        UpdateBar(_inv.OffHoldingItem, OffDamageBar, OffPowerBar, OffFuelBar, ShouldDisplayItem(Hand.OffHand) && !(_inv.MainHoldingItem?.definition?.TwoHanded() ?? false));
    }
    public void UpdateHand()
    {
        UpdateMain();
        UpdateOff();
    }
    private void UpdateMain()
    {
        var obj = _inv.GetMainUseObject();
        var icon = obj switch
        {
            HandMorph m => m.CanHoldItem && _inv.HoldingItem(Hand.MainHand) != null ? _inv.HoldingItem(Hand.MainHand).GetIcon() : m.Icon,
            ItemStack s => s.GetIcon(),
            _ => _inv.Arms?.GetIcon()
        };
        var iconmat = obj switch
        {
            HandMorph m => m.CanHoldItem && _inv.HoldingItem(Hand.MainHand) != null ? _inv.HoldingItem(Hand.MainHand).GetMaterial() : null,
            ItemStack s => s.GetMaterial(),
            _ => null
        };

        MainUseObject.GetChild(0).GetComponent<Image>().SetSprite(icon, iconmat);

        var a = _inv.HandMorph?.Icon;
        var b = _inv.Arms?.GetIcon();

        if (_inv.HandMorph)
        {
            StandbyHandMorph.gameObject.SetActive(true);
            StandbyHandMorph.GetChild(0).GetComponent<Image>().SetSprite(_inv.IsHandMorph ? b : a);
        }
        else
        {
            StandbyHandMorph.gameObject.SetActive(false);
        }

        UpdateMode();
        UpdateMainQuickSlot();
        UpdateMainBar();
    }

    private void UpdateOff()
    {
        var obj = _inv.GetOffUseObject();
        var icon = obj switch
        {
            HandMorph m => m.CanHoldItem && _inv.HoldingItem(Hand.OffHand) != null ? _inv.HoldingItem(Hand.OffHand).GetIcon() : m.Icon,
            ItemStack s => s.GetIcon(),
            _ => _inv.Arms?.GetIcon()
        };
        var iconmat = obj switch
        {
            HandMorph m => m.CanHoldItem && _inv.HoldingItem(Hand.OffHand) != null ? _inv.HoldingItem(Hand.OffHand).GetMaterial() : null,
            ItemStack s => s.GetMaterial(),
            _ => null
        };

        OffUseObject.GetChild(0).GetComponent<Image>().SetSprite(icon, iconmat);

        UpdateOffQuickSlot();
        UpdateOffBar();
    }

    public void UpdateFeet()
    {
        var a = _inv.FeetMorph?.Icon;
        var b = _inv.Legs.GetIcon();

        if (_inv.FeetMorph)
        {
            StandbyFeetMorph.gameObject.SetActive(true);
            UsingFeetMorph.GetChild(0).GetComponent<Image>().SetSprite(_inv.IsFeetMorph ? a : b);
            StandbyFeetMorph.GetChild(0).GetComponent<Image>().SetSprite(_inv.IsFeetMorph ? b : a);
        }
        else
        {
            UsingFeetMorph.GetChild(0).GetComponent<Image>().SetSprite(b);
            StandbyFeetMorph.gameObject.SetActive(false);
        }
    }
    private void UpdateMode()
    {
        if (_inv.IsHandMorph && _inv.HandMorph is IHasMode hasMode)
        {
            Mode.gameObject.SetActive(true);
            var pos = (_inv.ModeIndex);
            var prev = (_inv.ModeIndex - 1 + hasMode.ModeCount()) % hasMode.ModeCount();
            var next = (_inv.ModeIndex + 1) % hasMode.ModeCount();
            Mode.GetChild(0).GetComponent<Image>().SetSprite(hasMode.GetModeIcon(prev));
            Mode.GetChild(1).GetComponent<Image>().SetSprite(hasMode.GetModeIcon(pos));
            Mode.GetChild(2).GetComponent<Image>().SetSprite(hasMode.GetModeIcon(next));
        }
        else Mode.gameObject.SetActive(false);
    }
    private void UpdateMainQuickSlot()
    {
        SetThree(!(_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) && _inv.IsMainDraw, MainQuickSlot, _inv.MainItemIndex);
    }
    private void UpdateOffQuickSlot()
    {
        SetThree(!(_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) && _inv.IsOffDraw, OffQuickSlot, _inv.OffItemIndex);
    }
    private void SetThree(bool setActive, Transform quickSlot, int index)
    {
        if (setActive)
        {
            quickSlot.gameObject.SetActive(true);
            var pos = (index);
            var prev = (index + 3) % 4;
            var next = (index + 1) % 4;

            quickSlot.GetChild(0).GetComponent<ItemSlot>().UpdateDisplay(_inv.GetQuickSlotItem(prev));
            quickSlot.GetChild(1).GetComponent<ItemSlot>().UpdateDisplay(_inv.GetQuickSlotItem(pos));
            quickSlot.GetChild(2).GetComponent<ItemSlot>().UpdateDisplay(_inv.GetQuickSlotItem(next));
        }
        else quickSlot.gameObject.SetActive(false);
    }
    private void UpdateBar(ItemStack stack, Transform damageBar, Transform powerBar, Transform fuelBar, bool active)
    {
        damageBar.gameObject.SetActive(false);

        if (active && (stack?.ShouldDisplayPowerBar() ?? false))
        {
            powerBar.gameObject.SetActive(true);
            var scale = (float)stack.CurrentPower() / stack.MaxPower();
            powerBar.GetChild(1).GetComponent<Image>().fillAmount = float.IsNaN(scale) ? 0 : scale;
        }
        else powerBar.gameObject.SetActive(false);

        if (active && (stack?.ShouldDisplayFuelBar() ?? false))
        {
            fuelBar.gameObject.SetActive(true);
            var scale = (float)stack.CurrentFluidAmount() / stack.MaxFluidAmount();
            fuelBar.GetChild(1).GetComponent<Image>().fillAmount = float.IsNaN(scale) ? 0 : scale;
        }
        else fuelBar.gameObject.SetActive(false);
    }
    private bool ShouldDisplayItem(Hand hand)
    {
        return !(_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) && _inv.IsDraw(hand);
    }
}
