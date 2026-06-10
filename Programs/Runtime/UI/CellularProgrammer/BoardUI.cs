using MoreMountains.Feedbacks;
using Sirenix.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

public class BoardUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public MMF_Player DragFeedback;
    public MMF_Player DropFeedback;
    public MMF_Player DestroyFeedback;
    public ChipTag PatternBoard;
    private bool mouse_over;

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouse_over = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouse_over = false;
    }
    private bool ValidPosition(Vector2Int boardPosition)
    {
        return boardPosition.x >= 0 && boardPosition.y >= 0 && boardPosition.x <= 15 && boardPosition.y <= 15 && PatternBoard.Patterns[boardPosition.x, boardPosition.y].Definition is not Fault;
    }
    public Vector2Int GetPosFromPatternUI(PatternUI patternUI)
    {
        return PatternBoard.Patterns.FindPosition(patternUI.pattern);
    }

    /*
     * ¼s¼½
     */
    public void OnPatternBeginDrag(PatternUI coui)
    {
        var pos = GetPosFromPatternUI(coui);
        if (ValidPosition(pos))
        {
            PatternBoard.Patterns.GetPattern(pos) = null;
        }
        DragFeedback.PlayFeedbacks();
    }
    public void OnPatternEndDrag(PatternUI coui)
    {
        if (coui != null && mouse_over)
        {
            var distance = transform.InverseTransformPoint(coui.transform.position + coui.transform.TransformVector(new Vector3(8, 8)));

            var boardPos = Pattern.ToBoardPosition(distance);
            if (ValidPosition(boardPos))
            {
                PatternBoard.Patterns.GetPattern(boardPos) = coui.pattern;
                coui.transform.localPosition = Pattern.ToLocalPosition(boardPos);
            }
        }
        if (!PatternBoard.Patterns.Contains(coui.pattern))
        {
            GameManager.Instance.OpeningGui.BroadcastMessage("OnPatternDestroy", coui);
            Destroy(coui.gameObject);
            DestroyFeedback.PlayFeedbacks();
        }
        else
        {
            DropFeedback.PlayFeedbacks();
        }
    }
    /*
     * Debug¥Î
     */
    public void Save()
    {
        var data = SerializedChipData.FromChipTag(PatternBoard);
        byte[] bytes = SerializationUtility.SerializeValue<SerializedChipData>(data, DataFormat.JSON);
        GUIUtility.systemCopyBuffer = System.Text.Encoding.UTF8.GetString(bytes);
        //File.WriteAllBytes(path, bytes);
    }
    public void Load()
    {
        //byte[] bytes = File.ReadAllBytes(path);
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(GUIUtility.systemCopyBuffer);
        var data = SerializationUtility.DeserializeValue<SerializedChipData>(bytes, DataFormat.JSON);
        var chip = SerializedChipData.ToChipTag(data);
        PatternBoard.Patterns = chip.Patterns;
        PatternBoard.Unions = chip.Unions;
        GameManager.Instance.OpeningGui.BroadcastMessage("OnBoardLoad");
    }
}
