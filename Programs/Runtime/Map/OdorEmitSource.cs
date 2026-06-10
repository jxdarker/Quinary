using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OdorEmitSource : MonoBehaviour
{
    public OdorSource Odor;
    public virtual OdorSource OnSmell(PlayerSense Smeller)
    {
        return Odor;
    }
    public virtual bool CanSmell(PlayerSense Smeller)
    {
        return true;
    }
}
