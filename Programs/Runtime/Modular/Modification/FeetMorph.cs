using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class FeetMorph : Morph
{
    public float VelocityModifier = 1;
    public float KineticFrictionModifier = 1;
    public float StaticFrictionModifier = 1;
    public float PowerConsumSpeedModifier = 0;
    public bool Flying;
    public GameObject Feedback;
}
