using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIButton : SerializedMonoBehaviour, IPointerClickHandler
{
    public string Boardcast;

    public void OnPointerClick(PointerEventData eventData)
    {
        throw new NotImplementedException();
    }
}
