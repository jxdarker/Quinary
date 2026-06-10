using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IThrowable
{
    public IEnumerator Throw(ItemStack stack, Vector2 direction, GameObject shooter);
}