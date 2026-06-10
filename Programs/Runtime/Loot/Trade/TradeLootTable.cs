using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(menuName ="OWP/TradeLootTable")]
public class TradeLootTable : SerializedScriptableObject
{
    [TableList()]
    public List<TradeLootEntry> Trades;

    public virtual TradeData[] GenerateTradeDatas()
    {
        int total = IHasWeight.CalculateTotalWeight(Trades);
        TradeData[] td = new TradeData[8];
        for (int i = 0; i < 8; i++)
        {
            SpawnLootSingleTrade(ref td[i], total);
        }

        void SpawnLootSingleTrade(ref TradeData td, int totalweight)
        {
            int RandomWeight = Random.Range(1, totalweight);

            var index = IHasWeight.CalculateIndexOfNearestWeight(Trades, RandomWeight);
            td.SellItem = Trades[index].SellItem;
            td.Price = Random.Range(Trades[index].PriceRange.x, Trades[index].PriceRange.y);
            td.Stock = Random.Range(Trades[index].StockRange.x, Trades[index].StockRange.y);
        }
        return td;
    }
}
