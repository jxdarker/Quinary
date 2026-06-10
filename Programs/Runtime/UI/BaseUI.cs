using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseUI : SerializedMonoBehaviour
{
    public GameObject User;
    public GameObject Facility;

    public event Action<GameObject> OnClose;
    public virtual bool CanCloseUI() => true;
    public virtual void OnCloseUI(GameObject player)
    {
        OnClose?.Invoke(player);
    }
}
