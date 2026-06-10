using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.SmartFormat.PersistentVariables;
using UnityEngine.UI;

public class VendingMachineUI : BaseUI
{
    public VendingMachine VendingMachine;
    public ref int PlayerMoney => ref User.GetComponent<PlayerStatus>().Money;
    public Transform BuyingItems;
    public Transform SellingSlot;
    public ItemStorageUI SellingItemStockUI;
    private int _tempSellingPrice;
    public MMF_Player BuyFeedback;
    public MMF_Player SellFeedback;
    void Start()
    {
        VendingMachine = Facility.GetComponent<VendingMachine>();

        Facility.GetComponent<StorageFacility>().storage[0].OnStorageChange += RefreshSellingUI;
        SellingItemStockUI.SetStorage(Facility.GetComponent<StorageFacility>().storage[0]);
        SellingItemStockUI.UpdateSlots();
        RefreshBuyingUI();
        RefreshSellingUI();
    }
    void OnDestroy()
    {
        Facility.GetComponent<StorageFacility>().storage[0].OnStorageChange -= RefreshSellingUI;
    }
    public void RefreshBuyingUI()
    {
        for (int i = 0; i < 8; i++)
        {
            var slot = BuyingItems.GetChild(i);
            var trade = VendingMachine.Trades[i];
            var priceString = slot.Find("Price").GetComponent<LocalizeStringEvent>().StringReference["price"] as IntVariable;
            priceString.Value = trade.Price;
            var stockString = slot.Find("Stock").GetComponent<LocalizeStringEvent>().StringReference["stock"] as IntVariable;
            stockString.Value = trade.Stock;
            slot.Find("SellingItem").GetComponent<SellingItemRenderer>().ui = this;
            slot.Find("SellingItem").GetComponent<SellingItemRenderer>().UpdateDisplay(trade.SellItem);
            slot.Find("BuyButton").gameObject.SetActive(CanBuy(i));
        }
    }
    public void RefreshSellingUI()
    {
        var item = Facility.GetComponent<StorageFacility>().storage[0].Items[0, 0];
        if (item != null)
        {
            var price = item.definition.MarketPrice;
            var sellable = price != 0;
            var tgsell = price == -1;
            var priceRef = SellingSlot.Find("Price").GetComponent<LocalizeStringEvent>().StringReference;

            if (tgsell)
            {
                priceRef.TableEntryReference = "OOParts";

            }
            else if (sellable)
            {
                priceRef.TableEntryReference = "Price";
                RefreshSellingPrice(SellingSlot.Find("Slider").GetComponent<Slider>().value);
            }
            else
            {
                priceRef.TableEntryReference = "Unsoldable";
            }
            SellingSlot.Find("Price").gameObject.SetActive(true);
            SellingSlot.Find("SellButton").gameObject.SetActive(sellable);
            SellingSlot.Find("Slider").gameObject.SetActive(!tgsell);
        }
        else
        {
            SellingSlot.Find("Price").gameObject.SetActive(false);
            SellingSlot.Find("SellButton").gameObject.SetActive(false);
            SellingSlot.Find("Slider").gameObject.SetActive(false);
        }
    }
    public void RefreshSellingPrice(float value)
    {
        var item = Facility.GetComponent<StorageFacility>().storage[0].Items[0, 0];
        var price = item.definition.MarketPrice;
        var priceString = SellingSlot.Find("Price").GetComponent<LocalizeStringEvent>().StringReference["price"] as IntVariable;
        priceString.Value = _tempSellingPrice = Mathf.RoundToInt((1 + value) * price);
    }
    public bool CanBuy(int index)
    {
        ref var trade = ref VendingMachine.Trades[index];
        if (trade.Stock > 0 && PlayerMoney >= trade.Price) return true;
        else return false;
    }
    public void Buy(int index)
    {
        ref var trade = ref VendingMachine.Trades[index];
        trade.Stock--;
        PlayerMoney -= trade.Price;
        ItemFacility.CreateGameObjectWithForce(new(trade.SellItem), Facility.transform.position, Facility.transform.rotation.QuatToDir());
        BuyFeedback.PlayFeedbacks();
        RefreshBuyingUI();
    }
    public void Sell()
    {
        ref var item = ref Facility.GetComponent<StorageFacility>().storage[0].Items[0, 0];

        var percentage = SellingSlot.Find("Slider").GetComponent<Slider>().value;
        User.GetComponent<PlayerStatus>().AddNewSellingPost(item, _tempSellingPrice, percentage);
        Facility.GetComponent<StorageFacility>().storage[0].RemoveItem(ref item);

        SellFeedback.PlayFeedbacks();
        RefreshSellingUI();
    }
}