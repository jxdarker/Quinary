using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class WorldFeedbackController : SerializedMonoBehaviour
{
    public static WorldFeedbackController Instance;
    public Dictionary<TileBase, StepSoundType> SpecialStepSound;

    public void Start()
    {
        Instance = this;
    }
    public GameObject BlockFeedback;
    public GameObject BreakFeedback;
    public void PlayStepSound(Vector3 pos, bool IsRun = false, bool IsStalk = false, bool triggerBehaviorTreeEvent = false)
    {
        var posInt = pos.RoundToInt();
        var coveringposInt = (pos * 2).RoundToInt();
        var tile = MapManager.Instance.floor.GetTile(posInt);
        var coveringTile = MapManager.Instance.covering.GetTile(coveringposInt);
        if (coveringTile != null)
        {
            var type2 = SpecialStepSound.TryGetValue(coveringTile, out var type) ? type : StepSoundType.Water;
            var feedback = Instantiate(type2.GetSoundFeedback(IsRun), pos, Quaternion.identity);
            feedback.GetComponent<PlayMakerFSM>().enabled = triggerBehaviorTreeEvent;
        }
        else if(tile != null && !IsStalk)
        {
            var type2 = SpecialStepSound.TryGetValue(tile, out var type) ? type : StepSoundType.Tile;
            var feedback = Instantiate(type2.GetSoundFeedback(IsRun), pos, Quaternion.identity);
            feedback.GetComponent<PlayMakerFSM>().enabled = triggerBehaviorTreeEvent;
        }
    }
}
