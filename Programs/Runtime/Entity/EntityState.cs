using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityState
{

    public List<object> ActiveSource = new();
    public Func<bool> CanActive;
    public EntityState(Func<bool> CanActive)
    {
        this.CanActive = CanActive;
    }
    public void AddActiveSource()
    {

    }
    public void RemoveActiveSource()
    {

    }
    public bool IsInState()
    {
        return CanActive() && ActiveSource.Count == 0;
    }
}
