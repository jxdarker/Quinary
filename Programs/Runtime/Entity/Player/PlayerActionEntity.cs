using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Effects;
using Parts;
using Map;
using DunGen;
using CharlieMadeAThing.NeatoTags.Core;

public class PlayerActionEntity : ActionEntity
{
    public List<VisionaryAction> VisionaryActions;
    public void Start()
    {
        RecalculateVAction();
        GetComponent<PlayerInventory>().EquipmentStorage.OnStorageChange += RecalculateVAction;
        MapManager.Instance.BeforeSwitchLevel += BeforeSwitchLevel;
        MapManager.Instance.AfterSwitchLevel += AfterSwitchLevel;
    }
    public void RecalculateVAction()
    {
        var list1 = GetComponent<PlayerInventory>().Core?.tags.GetPartTag<RobofunctorInterface>().modifications ?? new();
        var list2 = GetComponent<PlayerInventory>().Core?.tags.GetPartTag<Soul>().modifications ?? new();
        VisionaryActions.RemoveAll(x => x is RobofunctorVAction);
        foreach (var functor in list1.Concat(list2))
        {
            if (functor is RobofunctorModification rm)
            {
                VisionaryActions.Add(new RobofunctorVAction(rm, GetComponent<EffectableEntity>()));
            }
        }
    }
    public IEnumerable<GameObject> GetAllAlly()
    {
        var controllables = VisionaryActions.OfType<SwitchControllerVAction>().Select(x => x.entity.gameObject);
        var commandables = VisionaryActions.OfType<CommandVAction>().Select(x => x.commandable);
        return controllables.Concat(commandables).Concat(new[] { gameObject });
    }
    public void BeforeSwitchLevel(MapSwitchData MapSwitchData)
    {
        if (MapSwitchData.DestinationPositionType != PlayerLevelSwitchMode.CustomPosition)
        {
            foreach (var va in VisionaryActions.OfType<SwitchControllerVAction>())
            {
                if (!IsInTile(va.entity.gameObject))
                {
                    va.entity.LoseControl();
                }
                else
                {
                    va.entity.transform.parent = null;
                }
            }
        }

        bool IsInTile(GameObject go)
        {
            return transform.parent.GetComponent<Tile>().Placement.Bounds.Contains(go.transform.position);
        }
    }
    public void AfterSwitchLevel(MapSwitchData MapSwitchData)
    {
        Debug.Log(GetNameGOPosition("Exit"));
        Debug.Log(GetNameGOPosition("Entrance"));
        var pos = MapSwitchData.DestinationPositionType switch {
            PlayerLevelSwitchMode.Upstair => GetNameGOPosition("Exit"), 
            PlayerLevelSwitchMode.Downstair => GetNameGOPosition("Entrance"),
            PlayerLevelSwitchMode.CustomPosition => MapSwitchData.CustomPosition
        };

        foreach (var va in VisionaryActions.OfType<SwitchControllerVAction>())
        {
            va.entity.transform.position = pos;
            va.entity.transform.parent = MapManager.Instance.Root;
        }

        transform.position = pos;
        Vector3 GetNameGOPosition(string name) => GameObject.Find(name).transform.position;
    }
    public void EnterChamber()
    {
        foreach (var collider in GetComponents<Collider2D>())
        {
            collider.enabled = false;
        }
        transform.Find("Preference").gameObject.SetActive(false);
    }
    public void LeaveChamber()
    {
        foreach (var collider in GetComponents<Collider2D>())
        {
            collider.enabled = true;
        }
        transform.Find("Preference").gameObject.SetActive(true);
    }
}