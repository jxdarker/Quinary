using System;
using System.Collections.Generic;
using UnityEngine;

public class EntitySense : AbstractEntitySense
{
    public Dictionary<ExtraSensoryType, float> ExtraSensory = new();
    public event Action<Vector3> OnHeard;
    public event Action<Vector3> OnSmelled;
    public event Action<Vector3> OnDetected; //電磁波
    public event Action<GameObject> OnPercieved; //靈魂
    //優先順序為 靈魂>視覺>電磁波>嗅覺>聽覺
    public void CauseHeard(Vector3 Pos)
    {
        OnHeard?.Invoke(Pos);
    }
    public void CauseSmelled(Vector3 Pos)
    {
        OnSmelled?.Invoke(Pos);
    }
    public void CauseDetected(Vector3 Pos)
    {
        OnDetected?.Invoke(Pos);
    }
    public void CausePercieved(GameObject Pos)
    {
        OnPercieved?.Invoke(Pos);
    }
    public virtual void FixedUpdate()
    {

    }
}
