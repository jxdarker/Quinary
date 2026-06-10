using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class CommandVAction : VisionaryAction
{
    public Sprite Icon;
    public List<CommandEnum> commands;
    public int index = 1;
    public GameObject commandable;
    public CommandVAction(List<CommandEnum> commands, GameObject commandable, Sprite Icon)
    {
        this.commands = commands;
        this.commandable = commandable;
        this.Icon = Icon;
    }
    public override void Action()
    {
        index = (index + 1) % commands.Count;
        commandable.GetComponent<CommandableEntity>().Command(commands[index]);
    }

    public override Sprite GetIcon()
    {
        return Icon;
    }

    public override string GetInfo()
    {
        return commands[index].ToString();
    }
}
