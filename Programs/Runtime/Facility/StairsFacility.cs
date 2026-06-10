using DunGen;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CharlieMadeAThing.NeatoTags.Core;
using System.Linq;
using Map;

public class StairsFacility : MonoBehaviour
{
    [ValueDropdown("Modes")]
    public bool StairMode;
    private static IEnumerable Modes = new ValueDropdownList<bool>()
    {
        { "Upstair", true },
        { "Downstair", false },
    };

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.HasTag("Player") && !collision.isTrigger)
        {
            Debug.Log("trigger",collision);
            if (StairMode) MapManager.Instance.SwitchFloor(new MapSwitchData(PlayerLevelSwitchMode.Upstair, MapManager.Instance.SaveData.CurrentLevel, MapManager.Instance.SaveData.CurrentLevel - 1));
            else MapManager.Instance.SwitchFloor(new MapSwitchData(PlayerLevelSwitchMode.Downstair, MapManager.Instance.SaveData.CurrentLevel, MapManager.Instance.SaveData.CurrentLevel + 1));
        }
    }
}
