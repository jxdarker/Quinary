using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobofunctorVAction : VisionaryAction
{
    public RobofunctorModification modification;
    public EffectableEntity player;

    public RobofunctorVAction(RobofunctorModification modification, EffectableEntity player)
    {
        this.modification = modification;
        this.player = player;
    }
    public override void Action()
    {
        if (!modification.IsRoboFunctorEnable(player))
        {
            modification.EnableRobofunctor(player);
        }
        else
        {
            modification.DisableRobofunctor(player);
        }
    }

    public override Sprite GetIcon()
    {
        return modification.ActionIcon;
    }

    public override string GetInfo()
    {
        return "";
    }
}
