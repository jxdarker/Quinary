using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockableRoom : SerializedMonoBehaviour
{
    public List<GameObject> lockables;
    public virtual void OnDistributeLock(int password)
    {
        foreach (var lockable in lockables)
        {
            if (lockable != null) lockable.GetComponent<ILockable>().OnDistributeLock(password);
            Debug.Log("lockk");
        }
    }
}