using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VendingMachine : SerializedMonoBehaviour
{
    public TradeLootTable Table;
    public TradeData[] Trades;
    void Start()
    {
        if(Table) Trades = Table.GenerateTradeDatas();
    }
}
