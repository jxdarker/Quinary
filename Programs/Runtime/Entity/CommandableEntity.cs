using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;
using Unity.Behavior;
using UnityEngine.AddressableAssets;

public class CommandableEntity : SerializedMonoBehaviour
{
    [SerializeField]
    public Sprite VActionIcon;
    public string Name;
    public List<CommandEnum> Commands;

    public event System.Action<CommandEnum> OnCommand;
    GameObject Owner
    {
        get
        {
            GetComponent<BehaviorGraphAgent>().BlackboardReference.GetVariableValue<GameObject>("Owner", out var val);
            return val;
        }
        set
        {
            GetComponent<BehaviorGraphAgent>().BlackboardReference.SetVariableValue("Owner", value);
        }
    }

    void Start()
    {
        var list = Owner.GetComponent<PlayerActionEntity>().VisionaryActions;
        if (Commands.Count > 1)
        {
            list.Add(new CommandVAction(Commands, gameObject, VActionIcon));
        }
    }
    void OnDestroy()
    {
        var list = Owner.GetComponent<PlayerActionEntity>().VisionaryActions;
        list.OfType<CommandVAction>().ToList().RemoveAll(x => x.commandable = gameObject);
    }
    public void SetOwner(GameObject Owner)
    {
        GetComponent<BehaviorGraphAgent>()?.BlackboardReference.SetVariableValue("Owner", Owner);
    }
    public void Command(CommandEnum command)
    {
        GetComponent<PlayMakerFSM>()?.SendEvent(command.ToString());
        OnCommand?.Invoke(command);
    }
}
