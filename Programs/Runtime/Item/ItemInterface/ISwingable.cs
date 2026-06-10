using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISwingable
{
    public IEnumerator Swing(ItemStack stack, GameObject actor);
}
