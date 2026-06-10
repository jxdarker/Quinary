using DunGen;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorFacility : MonoBehaviour, ILockable
{
    public int password;
    public void OnDistributeLock(int password)
    {
        this.password = password;
        GetComponent<PlayMakerFSM>()?.SendEvent("OnLock");
    }
}