using DunGen;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyTag : ItemTag
{
    public int password;
    public KeyTag()
    {

    }

    public KeyTag(int password)
    {
        this.password = password;
    }
}
