using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PatternStock : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public CellularProgrammerUI ui;
    public GameObject NewCreateComponent;
    public PatternDefinition Definition;

    public void OnBeginDrag(PointerEventData eventData)
    {
        NewCreateComponent = ui.CreateNewPattern(Definition);
        NewCreateComponent.GetComponent<PatternUI>().OnBeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        NewCreateComponent.GetComponent<PatternUI>().OnDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        NewCreateComponent.GetComponent<PatternUI>().OnEndDrag(eventData);
    }
    public void OnPointerClick(PointerEventData pointerEventData)
    {
        GameManager.Instance.OpeningGui.BroadcastMessage("OnPatternStockClicked", this);
    }
}