using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoTag : ItemTag
{
    public bool Setup = false;
    public Ammo Ammo;
    public AmmoTag()
    {
        Ammo = null;
    }
    public AmmoTag(Ammo ammo)
    {
        Ammo = ammo;
    }
}
