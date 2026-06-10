using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PatternUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public Pattern pattern;

    public Image UpArrow;
    public Image DownArrow;
    public Image LeftArrow;
    public Image RightArrow;

    public void Start()
    {
        UpdateAppearance();
    }
    public void UpdateAppearance()
    {
        GetComponent<Image>().sprite = pattern.Definition.Icon;

        UpArrow.gameObject.SetActive(false);
        DownArrow.gameObject.SetActive(false);
        LeftArrow.gameObject.SetActive(false);
        RightArrow.gameObject.SetActive(false);

        foreach (var v in pattern.Configs.Values)
        {
            var image = v.port switch
            {
                PortEnum.Up => UpArrow,
                PortEnum.Down => DownArrow,
                PortEnum.Left => LeftArrow,
                PortEnum.Right => RightArrow,
                _ => null
            };
            image?.SetSprite(Addressables.LoadAssetAsync<Sprite>($"UI/PortArrowIcon[{frontWord(v) + backWord(v)}]").WaitForCompletion());
        }

        string frontWord(PatternConfig Config) => Config switch
        {
            FlowConfig => "Process",
            ModifyConfig => "Modify",
            ParamConfig p => p.ParamType.ToString(),
            _ => "Process"
        };

        string backWord(PatternConfig Config) => Config.port.ToString();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (pattern.Definition is not Fault)
        {
            GetComponent<Image>().maskable = false;
            GameManager.Instance.OpeningGui.BroadcastMessage("OnPatternBeginDrag", this);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (pattern.Definition is not Fault)
        {
            Canvas TargetCanvas = GameManager.Instance.UICanvas;
            Vector2 _newPosition;
            Vector2 _mousePosition;
            _mousePosition = Mouse.current.position.ReadValue();

            RectTransformUtility.ScreenPointToLocalPointInRectangle(TargetCanvas.transform as RectTransform, _mousePosition, TargetCanvas.worldCamera, out _newPosition);
            transform.position = TargetCanvas.transform.TransformPoint(_newPosition) + transform.TransformVector(new Vector3(-8, -8));
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (pattern.Definition is not Fault)
        {
            GetComponent<Image>().maskable = true;
            GameManager.Instance.OpeningGui.BroadcastMessage("OnPatternEndDrag", this);
        }
    }
    /*
     * 廣播
     */
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnPatternClicked", this);
    }

    public void OnConfigChange(PatternConfig changed)
    {
        UpdateAppearance();
    }
}
