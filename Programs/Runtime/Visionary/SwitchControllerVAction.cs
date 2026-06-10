using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchControllerVAction : VisionaryAction
{
    public string Info;
    public Sprite Icon;
    public ControllableEntity entity;

    public SwitchControllerVAction(ControllableEntity entity, Sprite Icon)
    {
        this.entity = entity;
        this.Icon = Icon;
    }

    public override void Action()
    {
        GameManager.Instance.CloseGui();
        ClientController.Instance.SwitchControl(entity);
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
