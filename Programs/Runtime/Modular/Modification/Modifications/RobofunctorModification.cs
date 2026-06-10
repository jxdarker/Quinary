using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobofunctorModification : Modification
{
    public Effect RoboFunctorEffect;
    public Sprite ActionIcon;
    public bool IsRoboFunctorEnable(EffectableEntity player)
    {
        return player.HasEffect(RoboFunctorEffect);
    }
    public void EnableRobofunctor(EffectableEntity player)
    {
        if (!IsRoboFunctorEnable(player))
        {
            player.AddEffect(RoboFunctorEffect, 1, true);
        }
    }
    public void DisableRobofunctor(EffectableEntity player)
    {
        if (IsRoboFunctorEnable(player))
        {
            player.RemoveEffect(RoboFunctorEffect);
        }
    }
}
