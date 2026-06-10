using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDashable
{
    public IEnumerator Dash(ItemStack stack, GameObject actor);
    public void OnDashFrame(ItemStack stack, GameObject actor)
    {

    }
}
