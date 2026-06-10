using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Components;

public class ConfigListUI : MonoBehaviour
{ 
    /*
     * ¼s¼½
     */
    public void OnPatternClicked(PatternUI coui)
    {
        transform.MMDestroyAllChildren();
        foreach (var name in coui.pattern.Definition.ConfigTypes.Keys)
        {
            var go = Addressables.InstantiateAsync("UI/PatternConfig", transform).WaitForCompletion();
            go.GetComponent<PatternConfigUI>().Initialize(coui.pattern.Configs[name], name);
        }
    }
    public void OnPatternDestroy(PatternUI coui)
    {
        transform.MMDestroyAllChildren();
    }
}
