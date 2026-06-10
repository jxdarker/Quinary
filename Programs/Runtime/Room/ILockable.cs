using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILockable
{
    /*void Start()
    {
        MapManager.Instance.Lockables.Add(this);
    }*/
    public abstract void OnDistributeLock(int password);
}
