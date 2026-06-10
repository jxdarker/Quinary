using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ReticleUI : MonoBehaviour
{
	protected Vector2 _newPosition;
	protected Vector2 _mousePosition;

	protected virtual void LateUpdate()
	{
		var TargetCanvas = GameManager.Instance.UICanvas;
		var t = PlayerHUD.Instance.transform;
		_mousePosition = Mouse.current.position.ReadValue();

		RectTransformUtility.ScreenPointToLocalPointInRectangle(t as RectTransform, _mousePosition, TargetCanvas.worldCamera, out _newPosition);
		transform.position = t.TransformPoint(_newPosition);
	}
}
