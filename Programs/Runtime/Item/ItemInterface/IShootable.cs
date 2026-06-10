using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IShootable
{
    public virtual bool CanShoot(ItemStack stack, GameObject shooter)
    {
        return true;
    }
    public void Shoot(ItemStack stack, GameObject shooter);
}
