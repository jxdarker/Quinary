using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Sirenix.Serialization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class CellularProgrammerUI : BaseUI
{
    public BoardUI BoardUI;
    public GameObject PatternStock;
    public GameObject PatternUIPrefab;

    public PatternUI SelectedPattern;

    //StockList
    public Transform PatternStockList;
    public int StockListFix;

    //Union
    public UnionListUI UnionListUI;

    public void Start()
    {
        var chiptag = GameManager.Instance.Player.GetComponent<PlayerInventory>().Chip.tags.GetChipTag();
        BoardUI.PatternBoard = chiptag;

        UpdateBoard();
        UnionListUI.Initialize(chiptag.Unions);
    }
    public void UpdateBoard()
    {
        BoardUI.transform.MMDestroyAllChildren();
        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (BoardUI.PatternBoard.Patterns[i, j] != null)
                {
                    InstantiatePattern(BoardUI.PatternBoard.Patterns[i, j], new Vector2Int(i, j));
                }
            }
        }
    }
    public void UpdateDisplayComponentsCreator(int sort)
    {
        PatternStockList.MMDestroyAllChildren();

        var list = Addressables.LoadAssetsAsync<PatternDefinition>("Pattern", def => {
            if ((int)def.Category != sort) return;
            var go = Instantiate(PatternStock, PatternStockList);
            go.GetComponent<PatternStock>().Definition = def;
            go.GetComponent<PatternStock>().ui = this;
            go.transform.GetChild(0).gameObject.GetComponent<Image>().sprite = def.Icon;
        }).WaitForCompletion();
    }
    /*
     * 
     */
    public GameObject InstantiatePattern(Pattern pattern, Vector2Int pos)
    {
        var c = CreatePattern(pattern);
        c.transform.localPosition = Pattern.ToLocalPosition(pos);
        return c;
    }
    public GameObject CreateNewPattern(PatternDefinition definition)
    {
        var d = new Pattern(definition);
        var c = CreatePattern(d);
        return c;
    }
    public GameObject CreatePattern(Pattern component)
    {
        var c = Instantiate(PatternUIPrefab, BoardUI.transform);
        var onui = c.GetComponent<PatternUI>();
        onui.pattern = component;
        return c;
    }
    /*
     * ¶s¿…
     */
    public void Save(int i)
    {
        ES3.Save<ChipTag>("ChipTag" + i, BoardUI.PatternBoard);
    }
    public void Load(int i)
    {
        var loaded = ES3.Load<ChipTag>("ChipTag" + i);
        BoardUI.PatternBoard.Patterns = loaded.Patterns;
        BoardUI.PatternBoard.Unions = loaded.Unions;
        GameManager.Instance.OpeningGui.BroadcastMessage("OnBoardLoad");
    }

    /*
     * ºsºΩ
     */
    public void OnPatternClicked(PatternUI coui)
    {
        SelectedPattern = coui;
    }
    public void OnConfigChange(PatternConfig changed)
    {
        foreach (var config in SelectedPattern.pattern.Configs.Values)
        {
            if (config != changed && config.port == changed.port)
            {
                config.port = PortEnum.Self;
            }
        }
    }
    public void OnBoardLoad()
    {
        UpdateBoard();
    }
}
