using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using UnityEngine.AddressableAssets;
using System;
using MoreMountains.Tools;
public class VisionaryUI : BaseUI
{
    private PlayerActionEntity _player;
    public VisionaryActionCategory category;
    public Text Money;
    void Start()
    {
        _player = GameManager.Instance.Player.GetComponent<PlayerActionEntity>();
        Money.text = _player.GetComponent<PlayerStatus>().Money +" SC";
    }
    public void RefreshAllButton()
    {
        transform.Find("CategoryList").gameObject.SetActive(false);
        transform.Find("ActionList").gameObject.SetActive(true);
        transform.Find("ActionList").MMDestroyAllChildren();

        for (int i = 0; i < _player.VisionaryActions.Count; i++)
        {
            var va = _player.VisionaryActions[i];
            if (va.GetType() == category.ToType())
            {
                InstantiateActionButton(i, va.GetIcon(), va.GetInfo());
            }
        }
    }
    public GameObject InstantiateActionButton(int index, Sprite icon, string info)
    {
        var prefab = Addressables.LoadAssetAsync<GameObject>("Visionary/Action").WaitForCompletion();
        var inst = Instantiate(prefab, transform.Find("ActionList"));
        //設置Action
        inst.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmGameObject("Visionary").Value = gameObject;
        inst.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmInt("Index").Value = index;
        //設置外觀
        if (icon) inst.transform.GetComponent<Image>().sprite = icon;
        inst.transform.GetChild(0).GetComponent<Text>().text = info;
        return inst;
    }
    /*
     * Boardcast
     */
    public void OnCategoryClick(VisionaryActionCategory category)
    {
        this.category = category;
        RefreshAllButton();
    }
    public void OnActionClick(int index)
    {
        _player.VisionaryActions[index].Action();
        RefreshAllButton();
    }
}