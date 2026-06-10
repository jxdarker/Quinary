using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetonateVAction : VisionaryAction
{
    public Sprite Icon;
    public BombEntity entity;
    public DetonateVAction(BombEntity entity, Sprite Icon)
    {
        this.entity = entity;
        this.Icon = Icon;
    }
    public override void Action()
    {
        entity.Detonate();
        GameManager.Instance.CloseGui();
    }

    public override Sprite GetIcon()
    {
        return Icon;
    }

    public override string GetInfo()
    {
        return "";
    }
}
