using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class InfoHologramUI : BaseUI
{
    public LocalizeStringEvent lse;
    public void SetText(string text)
    {
        lse.StringReference.TableEntryReference = text;
    }
}
