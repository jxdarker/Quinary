using System.Collections.Generic;
using UnityEngine;

public class ConservatismTrait : Trait, IOnCraft
{
    public int GetDecreaseFactor(ItemStack stack)
    {
        var di = stack.definition as IModular;
        var d = IModular.DefaultStabilityAndMesatude(stack);
        var n = di.GetStabilityAndMesatude(stack);
        return Mathf.Max(d.stability - n.stability, 0) + Mathf.Max(d.mesatude - n.mesatude, 0);
    }

    public void OnCraft(ItemStack stack)
    {
        //若stack中有這個part 那就給他一個降低耐久的modification
    }
}
