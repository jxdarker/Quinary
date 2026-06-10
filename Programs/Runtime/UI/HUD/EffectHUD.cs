using MoreMountains.Tools;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class EffectHUD : MonoBehaviour
{
    private GameObject _player => GameManager.Instance.Player;
    public void UpdateEffect()
    {
        transform.MMDestroyAllChildren();
        foreach (var effect in _player.GetComponent<EffectableEntity>().EffectList)
        {
            var instance = Addressables.InstantiateAsync("UI/HUD/EffectInstance", transform).WaitForCompletion();
            instance.GetComponent<Image>().sprite = effect.effect.Icon;
        }
    }
}
