using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DragSlot : ItemSlot
{
    public static GameObject Dragging;
    public ItemStorage Storage = new(new Vector2Int(1, 1), ItemContainerFilterType.None, ItemContainerFilterType.None);
    public ref ItemStack Item => ref Storage.Items[0, 0];
    public void FixedUpdate()
    {
        transform.position = GetMousePos();
    }
    public static Vector3 GetMousePos()
    {
        var _mousePosition = Mouse.current.position.ReadValue();
        var TargetCanvas = GameManager.Instance.UICanvas;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(TargetCanvas.transform as RectTransform, _mousePosition, TargetCanvas.worldCamera, out Vector2 _newPosition);
        return TargetCanvas.transform.TransformPoint(_newPosition);
    }
    public static GameObject GetNewDragSlot()
    {
        return Instantiate(Addressables.LoadAssetAsync<GameObject>("UI/DragSlot").WaitForCompletion(), GetMousePos(), Quaternion.identity, GameManager.Instance.OpeningGui.transform);
    }
}
