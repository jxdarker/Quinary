using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKeySpawnable
{
    /*void Start()
    {
        MapManager.Instance.KeySpawnables.Add(this);
    }*/
    public abstract void OnDistributeKey(int password);
}
