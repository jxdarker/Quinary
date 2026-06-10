using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using ZetanStudio.UI;

public class PlayerInputEntity : ControllableEntity
{
    public bool Shift;
    public bool Ctrl;

    private PlayerInventory _inv;
    protected override void Start()
    {
        _inv = GetComponent<PlayerInventory>();
    }

    protected override void OnDestroy()
    {

    }
    /*
     * ¼s¼½
     */
    public override void OnVision(InputValue context)
    {
        if (GameManager.Instance.OpeningGui != null || GetComponent<PlayerCellularCompiler>().fsm.Fsm.ActiveStateName != "Stop") return;
        base.OnVision(context);
    }
    public void OnShift(InputValue context)
    {
        Shift = context.isPressed;
    }
    public void OnCtrl(InputValue context)
    {
        Ctrl = context.isPressed;
    }
    public void OnInventory(InputValue context)
    {
        GameManager.Instance.OpenGui("Inventory", gameObject);
    }
    public void OnVisionary(InputValue context)
    {
        GameManager.Instance.OpenGui("Visionary", gameObject);
    }
    public void OnPause(InputValue context)
    {
        GameManager.Instance.OpenGui("Settings");
    }
    public void OnInteract(InputValue context)
    {
        if (GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        else
        {
            var facility = GetInteractFacility(gameObject);
            facility?.SendEvent("OnInteract");
        }

    }
    public override void OnClose(InputValue context)
    {
        var openinggui = GameManager.Instance.OpeningGui;
        if (openinggui != null)
        {
            var baseui = GameManager.Instance.OpeningGui.GetComponent<BaseUI>();
            var latheui = GameManager.Instance.OpeningGui.GetComponent<LatheUI>();
            if (baseui == null || baseui.CanCloseUI())
            {
                GameManager.Instance.CloseGui();
            }
            else if (latheui != null)
            {
                latheui.CantExitFeedback.PlayFeedbacks();
            }
        }
        WindowManager.CloseAll();
    }
    public void OnSkip(InputValue context)
    {
        
    }
    public void OnMainHandUse(InputValue context)
    {
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        else
        {
            _inv._nowMainHolding = context.isPressed;
        }
    }
    public void OnOffHandUse(InputValue context)
    {
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        else
        {
            _inv._nowOffHolding = context.isPressed;
        }
    }
    public void OnMorphHand(InputValue context)
    {
        if (GameManager.Instance.OpeningGui != null) return;
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (_inv.IsHandMorph) _inv.UnmorphHand();
        else _inv.MorphHand();
    }
    public void OnMorphFeet(InputValue context)
    {
        if (GameManager.Instance.OpeningGui != null) return;
        if (_inv.IsFeetMorph) _inv.UnmorphFeet();
        else _inv.MorphFeet();
    }

    public void OnToggleMain(InputValue context)
    {
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (!(_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem))
        {
            if (_inv.IsMainDraw) _inv.Holster(Hand.MainHand);
            else _inv.Draw(Hand.MainHand);
        }
    }
    public void OnToggleOff(InputValue context)
    {
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (!(_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem))
        {
            if (_inv.IsOffDraw) _inv.Holster(Hand.OffHand);
            else _inv.Draw(Hand.OffHand);
        }
    }
    public void OnMainHandLeft(InputValue context)
    {
        if (_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) return;
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (_inv.IsMainDraw) _inv.ChangeHoldingItem(Hand.MainHand, (_inv.MainItemIndex + 1) % 4);
        else _inv.Draw(Hand.MainHand);
    }
    public void OnOffHandLeft(InputValue context)
    {
        if (_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) return;
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (_inv.IsOffDraw)
        {
            for (int i = 1; i <= 4; i++)
            {
                var index = (_inv.OffItemIndex + i) % 4;
                if (_inv.GetQuickSlotItem(index) == null || !_inv.GetQuickSlotItem(index).definition.TwoHanded())
                {
                    _inv.ChangeHoldingItem(Hand.OffHand, index);
                    return;
                }
            }
            _inv.Holster(Hand.OffHand);
        }
        else _inv.Draw(Hand.OffHand);
    }
    public void OnMainHandRight(InputValue context)
    {
        if (_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) return;
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (_inv.IsMainDraw) _inv.ChangeHoldingItem(Hand.MainHand, (_inv.MainItemIndex + 3) % 4);
        else _inv.Draw(Hand.MainHand);
    }
    public void OnOffHandRight(InputValue context)
    {
        if (_inv.IsHandMorph && !_inv.HandMorph.CanHoldItem) return;
        if (context.isPressed && GetComponent<ActionEntity>().IsInProgress)
        {
            GetComponent<ActionEntity>().CancelProgressAction();
        }
        if (_inv.IsOffDraw)
        {
            for (int i = 3; i >= 0; i--)
            {
                var index = (_inv.OffItemIndex + i) % 4;
                if (_inv.GetQuickSlotItem(index) == null || !_inv.GetQuickSlotItem(index).definition.TwoHanded())
                {
                    _inv.ChangeHoldingItem(Hand.OffHand, index);
                    return;
                }
            }
            _inv.Holster(Hand.OffHand);
        }
        else _inv.Draw(Hand.OffHand);
    }
    public void OnModeLeft(InputValue context)
    {
        if (_inv.IsHandMorph && _inv.HandMorph is IHasMode)
        {
            _inv.ChangeMode((_inv.ModeIndex + 1) % _inv.ModeCount);
        }
    }
    public void OnModeRight(InputValue context)
    {
        if (_inv.IsHandMorph && _inv.HandMorph is IHasMode)
        {
           _inv.ChangeMode((_inv.ModeIndex + _inv.ModeCount - 1) % _inv.ModeCount);
        }
    }
    public void OnPickUp(InputValue context)
    {
        if (GameManager.Instance.OpeningGui != null) return;

        var facility = ItemFacility.GetItemFacility(gameObject);
        facility?.TryPick(_inv);
    }
    public void OnDrop(InputValue context)
    {
        if (Keyboard.current.ctrlKey.isPressed)
        {
            ref var item = ref _inv.HoldingItem(Hand.OffHand);
            if (item != null && _inv.IsDraw(Hand.OffHand))
            {
                ItemFacility.CreateGameObject(item, transform.position, null);
                _inv.MainStorage.RemoveItem(ref item);
            }
        }
        else
        {
            ref var item = ref _inv.HoldingItem(Hand.MainHand);
            if (item != null && _inv.IsDraw(Hand.MainHand))
            {
                ItemFacility.CreateGameObject(item, transform.position, null);
                _inv.MainStorage.RemoveItem(ref item);
            }
        }
    }
    public static PlayMakerFSM GetInteractFacility(GameObject player)
    {
        List<Collider2D> a = new();
        if (Physics2D.OverlapCircle(player.transform.position, 1.5f, PhysicsUtilities.UseTrigger, a) != 0)
        {
            var ordered = from x in a let b = PlayMakerFSM.FindFsmOnGameObject(x.gameObject, "Interact") where b orderby x.Distance(player.GetComponent<Collider2D>()).distance ascending select b;
            if (ordered.Count() != 0)
            {
                return ordered.First();
            }
        }
        return null;
    }
}