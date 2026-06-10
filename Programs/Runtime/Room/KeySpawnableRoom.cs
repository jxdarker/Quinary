using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DunGen;

public class KeySpawnableRoom : SerializedMonoBehaviour
{
    public List<IKeySpawnable> spawnables;

    public virtual void OnDistributeKey(int password, RandomStream rs)
    {
        spawnables.Concat(GetComponentsInChildren<IKeySpawnable>());
        if (spawnables.Count() > 0)
        {
            var rand = rs.Next(0, spawnables.Count());
            spawnables[rand].OnDistributeKey(password);
        }
    }
}
