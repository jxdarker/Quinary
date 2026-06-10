using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class PatternInfoUI : MonoBehaviour
{
    public Text Name;
    public Image Image;
    public LocalizeStringEvent lsedecs;
    /*
     * ¼s¼½
     */
    public void OnPatternClicked(PatternUI coui)
    {
        var pattern = coui.pattern;
        Name.text = pattern?.Definition.GetUnlocalizedNameKey();
        Image.sprite = pattern.Definition.Icon;
        lsedecs.StringReference.TableEntryReference = pattern?.Definition.GetUnlocalizedNameKey();
    }
    public void OnPatternStockClicked(PatternStock coui)
    {
        var pattern = coui;
        Name.text = pattern?.Definition.GetUnlocalizedNameKey();
        Image.sprite = pattern.Definition.Icon;
        lsedecs.StringReference.TableEntryReference = pattern?.Definition.GetUnlocalizedNameKey();
    }
}
