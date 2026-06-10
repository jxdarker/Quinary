using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Parts;
using System.Linq;
using UnityEngine.InputSystem;

public class PlayerInventory : SerializedMonoBehaviour
{
    public event Action OnEquipmentChange;
    public event Action OnInventoryChange;
    [SerializeField]
    private List<ItemStorage> _storage = new();


    public bool _nowMainHolding;
    public bool _nowOffHolding;
    public bool _previousMainHolding;
    public bool _previousOffHolding;

    /*
     * 使用的東西們
     */
    public bool IsMainDraw;
    public bool IsOffDraw;
    public bool IsHandMorph;
    public bool IsFeetMorph;
    public int MainItemIndex;
    public int OffItemIndex;
    public int ModeIndex;

    public float MainUsingTime;
    public void Start()
    {
        OnEquipmentChange += RecheckTrait;
    }

    public void FixedUpdate()
    {
        switch (_nowMainHolding, _previousMainHolding)
        {
            case (true, true):
                MainUseTick();
                break;
            case (false, true):
                MainUseEnd();
                break;
            case (true, false):
                MainUseStart();
                break;
            default:
                break;
        }
        switch (_nowOffHolding, _previousOffHolding)
        {
            case (true, true):
                OffUseTick();
                break;
            case (false, true):
                OffUseEnd();
                break;
            case (true, false):
                OffUseStart();
                break;
            default:
                break;
        }

        _previousMainHolding = _nowMainHolding;
        _previousOffHolding = _nowOffHolding;
    }

    public int ModeCount { get => HandMorph is IHasMode hasMode ? hasMode.ModeCount() : 0; }
    public ref ItemStack HoldingItem(Hand hand)
    {
        if (hand == Hand.MainHand)
        {
            return ref MainHoldingItem;
        }
        else
        {
            return ref OffHoldingItem;
        }
    }
    public bool IsDraw(Hand hand)
    {
        if (hand == Hand.MainHand) return IsMainDraw;
        else return IsOffDraw;
    }
    public ref ItemStack MainHoldingItem { get => ref GetQuickSlotItem(MainItemIndex); }
    public ref ItemStack OffHoldingItem { get => ref GetQuickSlotItem(OffItemIndex); }
    public HandMorph HandMorph => Arms?.GetPartDefinition<HandMorph>();
    public FeetMorph FeetMorph => Legs?.GetPartDefinition<FeetMorph>();

    /*
     * 空間們
     */
    public ItemStorage EquipmentStorage { get => _storage[0]; }
    public ItemStorage MainStorage { get => _storage[1]; }
    public List<ItemStack> QuickSlots()
    {
        var results = new List<ItemStack>();
        for (int i = 0;i < 4;i++)
        {
            results.Add(_storage[1].Items[0, i]);
        }
        return results;
    }
    public ItemStorage ContainerStorage { get => _storage[2]; }

    /*
     * 裝備們
     */
    public ItemStack Core { get => EquipmentStorage.Items[0, 0]; set => EquipmentStorage.Items[0, 0] = value; }
    public ItemStack Chip { get => EquipmentStorage.Items[0, 1]; set => EquipmentStorage.Items[0, 1] = value; }
    public ItemStack Head { get => EquipmentStorage.Items[0, 2]; set => EquipmentStorage.Items[0, 2] = value; }
    public ItemStack Body { get => EquipmentStorage.Items[0, 3]; set => EquipmentStorage.Items[0, 3] = value; }
    public ItemStack Arms { get => EquipmentStorage.Items[0, 4]; set => EquipmentStorage.Items[0, 4] = value; }
    public ItemStack Legs { get => EquipmentStorage.Items[0, 5]; set => EquipmentStorage.Items[0, 5] = value; }

    public bool AddItem(ItemStack itemStack)
    {
        var b = MainStorage.AddItem(itemStack);
        if (itemStack == MainHoldingItem) StartHoldItem(Hand.MainHand);
        if (itemStack == OffHoldingItem) StartHoldItem(Hand.OffHand);
        return b;
    }
    public void SetHoldingItem(ItemStack itemStack, Hand hand)
    {
        if (HoldingItem(hand) != null) EndHoldItem(hand);
        MainStorage.SetItem(itemStack, (0, hand == Hand.MainHand ? MainItemIndex : OffItemIndex));
        StartHoldItem(hand);
    }
    public ref ItemStack GetItem(int dim, int x, int y)
    {
        return ref _storage[dim].Items[x, y];
    }
    public bool ConsumeHoldingItem(Hand hand, int amount)
    {
        return MainStorage.ConsumeItem((0, hand == Hand.MainHand ? MainItemIndex : OffItemIndex), amount);
    }
    public bool ConsumeItem(ItemDefinition item, int amount)
    {
        return MainStorage.ConsumeItem(item, amount);
    }

    /*
     * 快捷欄們
     */

    public void MorphHand()
    {
        if (HandMorph == null) return;
        HandMorph?.MorphStart(Arms, gameObject);

        IsHandMorph = true;
        IsMainDraw = false;
        IsOffDraw = false;
        _previousMainHolding = false;
        _previousOffHolding = false;

        OnInventoryChange?.Invoke();
    }
    public void MorphFeet()
    {
        if (FeetMorph == null) return;
        FeetMorph?.MorphStart(Arms, gameObject);

        IsFeetMorph = true;
        OnInventoryChange?.Invoke();
    }
    public void UnmorphHand()
    {
        HandMorph?.MorphEnd(Legs, gameObject);

        IsHandMorph = false;
        OnInventoryChange?.Invoke();
    }
    public void UnmorphFeet()
    {
        FeetMorph?.MorphEnd(Legs, gameObject);

        IsFeetMorph = false;
        OnInventoryChange?.Invoke();
    }
    public void Draw(Hand hand)
    {
        if (hand == Hand.MainHand) IsMainDraw = true;
        else IsOffDraw = true;
        CheckTwoHand(hand);
        OnInventoryChange?.Invoke();
    }
    public void Holster(Hand hand)
    {
        if (hand == Hand.MainHand) IsMainDraw = false;
        else IsOffDraw = false;
        CheckTwoHand(hand);
        OnInventoryChange?.Invoke();
        if (hand == Hand.MainHand) _previousMainHolding = false;
        else _previousOffHolding = false;
    }
    public void ChangeHoldingItem(Hand hand, int index)
    {
        EndHoldItem(hand);
        if (hand == Hand.MainHand) MainItemIndex = index;
        else OffItemIndex = index;
        StartHoldItem(hand);

        CheckTwoHand(hand);

        OnInventoryChange?.Invoke();
    }
    public void ChangeMode(int index)
    {
        ModeIndex = index;
        OnInventoryChange?.Invoke();
    }
    private void StartHoldItem(Hand hand)
    {
        if (hand == Hand.MainHand && MainHoldingItem?.definition is IQuickSlotUsable i) i.HoldStart(hand, MainHoldingItem, gameObject);
        else if (hand == Hand.OffHand && OffHoldingItem?.definition is IQuickSlotUsable j) j.HoldStart(hand, OffHoldingItem, gameObject);
    }
    private void EndHoldItem(Hand hand)
    {
        if (hand == Hand.MainHand && MainHoldingItem?.definition is IQuickSlotUsable i) i.HoldEnd(hand, MainHoldingItem, gameObject);
        else if (hand == Hand.OffHand && OffHoldingItem?.definition is IQuickSlotUsable j) j.HoldEnd(hand, OffHoldingItem, gameObject);
    }
    private void CheckTwoHand(Hand reference)
    {
        if (MainHoldingItem != null)
        {
            if (MainHoldingItem.definition.TwoHanded() && reference == Hand.MainHand)
            {
                IsOffDraw = IsMainDraw;
                OffItemIndex = MainItemIndex;
            }
            if (MainHoldingItem.definition.TwoHanded() && reference == Hand.OffHand)
            {
                Holster(Hand.MainHand);
            }
        }
        if (OffHoldingItem != null)
        {
            if (OffHoldingItem.definition.TwoHanded() && reference == Hand.OffHand)
            {
                IsMainDraw = IsOffDraw;
                MainItemIndex = OffItemIndex;
            }
            if (OffHoldingItem.definition.TwoHanded() && reference == Hand.MainHand)
            {
                Holster(Hand.OffHand);
            }
        }
    }
    public ref ItemStack GetQuickSlotItem(int index) => ref MainStorage.Items[0, index];
    public object GetMainUseObject()
    {
        return (IsHandMorph, IsMainDraw) switch
        {
            (true, _) => HandMorph,
            (_, false) => Arms,
            (_, true) => MainHoldingItem
        };
    }
    public object GetOffUseObject()
    {
        return (IsHandMorph, IsOffDraw, OffHoldingItem?.definition.TwoHanded() ?? false) switch
        {
            (true, _, _) => HandMorph,
            (_, false, _) => Arms,
            (_, true, true) => MainHoldingItem,
            (_, true, false) => OffHoldingItem
        };
    }
    public void MainUseStart()
    {
        var i = GetMainUseObject();
        if (i is HandMorph m) m.UseStart(Hand.MainHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseStart(Hand.MainHand, s, gameObject);
        MainUsingTime = 0;
    }
    public void MainUseTick()
    {
        var i = GetMainUseObject();
        if (i is HandMorph m) m.UseTick(Hand.MainHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseTick(Hand.MainHand, s, gameObject);
        MainUsingTime += Time.fixedDeltaTime;
    }
    public void MainUseEnd()
    {
        var i = GetMainUseObject();
        if (i is HandMorph m) m.UseEnd(Hand.MainHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseEnd(Hand.MainHand, s, gameObject);
        MainUsingTime = 0;
    }
    public void OffUseStart()
    {
        var i = GetOffUseObject();
        if (i is HandMorph m) m.UseStart(Hand.OffHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseStart(Hand.OffHand, s, gameObject);
    }
    public void OffUseTick()
    {
        var i = GetMainUseObject();
        if (i is HandMorph m) m.UseTick(Hand.OffHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseTick(Hand.OffHand, s, gameObject);
    }
    public void OffUseEnd()
    {
        var i = GetOffUseObject();
        if (i is HandMorph m) m.UseEnd(Hand.OffHand, Arms, gameObject);
        else if (i is ItemStack s && s.definition is IQuickSlotUsable n) n.UseEnd(Hand.OffHand, s, gameObject);
    }
    public void DropHoldingItem(Hand hand)
    {
        ref var item = ref HoldingItem(hand);
        if (item != null && IsDraw(hand))
        {
            ItemFacility.CreateGameObject(item, transform.position, null);
            MainStorage.RemoveItem(ref item);
            OnInventoryChange?.Invoke();
        }
    }
    public float GetMoveSpeedModifier()
    {
        float modifier = 0;

        foreach (var i in ContainerStorage.Items)
        {
            if (i?.definition is ItemContainer ic) modifier += ic.MovementSpeedModifier;
        }
        if (IsMainDraw && MainHoldingItem != null) modifier += MainHoldingItem.definition.HoldingSpeedModifier(MainHoldingItem);
        if (IsOffDraw && OffHoldingItem != null) modifier += OffHoldingItem.definition.HoldingSpeedModifier(OffHoldingItem);

        return modifier;
    }
    public float GetFuelConsumeModifier()
    {
        float modifier = 0;

        foreach (var i in ContainerStorage.Items)
        {
            if (i?.definition is ItemContainer ic) modifier += ic.FuelConsumeSpeedModifier;
        }

        return modifier;
    }
    public float GetPowerConsumeModifier()
    {
        float modifier = 0;

        if (IsFeetMorph)
        {
            modifier += FeetMorph.PowerConsumSpeedModifier;
        }

        return modifier;
    }
    public IEnumerable<ItemStack> Equipments
    {
        get
        {
            yield return EquipmentStorage.Items[0, 2];
            yield return EquipmentStorage.Items[0, 3];
            yield return EquipmentStorage.Items[0, 4];
            yield return EquipmentStorage.Items[0, 5];
        }
    }

    public void RecheckTrait()
    {
        foreach (var stack in Equipments)
        {
            var def = stack.definition as Equipment;
            var traits = stack.tags.GetPartTags().SelectMany(x => x.material.Traits);
            foreach (var trait in traits)
            {
                switch (trait)
                {
                    case IOnEffect ioe:
                        GetComponent<EffectableEntity>().OnEffectStart += ioe.OnEffectStart;
                        GetComponent<EffectableEntity>().OnEffectEnd += ioe.OnEffectEnd;
                        break;
                }
            }
        }
    }
}
