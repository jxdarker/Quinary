using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface INeedAmmo
{
    public bool IsValidAmmo(ItemStack stack);
}
