using DunGen;
using Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class ControllableEntity : SerializedMonoBehaviour
{
    public Vector2 MousePos;
    public Vector2 MouseWorldPos;
    public Vector2 MovingDirection;
    public GameObject Owner;
    public PlayerInput InputAction;
    public Sprite VActionIcon;
    protected virtual void Start()
    {
        GainControl();
    }
    protected virtual void OnDestroy()
    {
        LoseControl();
    }
    public virtual void OnClose(InputValue context)
    {
        ClientController.Instance.SwitchControlToPlayer();
    }

    public virtual void OnVision(InputValue context)
    {
        MousePos = context.Get<Vector2>();

        MouseWorldPos = Camera.main.ScreenToWorldPoint(MousePos);
        var dif = MouseWorldPos - (Vector2)transform.position;
        transform.rotation = Quaternion.Euler(0, 0, Vector2Extension.VecToDeg(dif));
    }
    public virtual void OnMove(InputValue context)
    {
        if (GameManager.Instance.OpeningGui != null) return;
        MovingDirection = context.Get<Vector2>();
    }
    public virtual void OnBeginControl()
    {

    }
    public virtual void OnEndControl()
    {

    }
    public virtual void GainControl()
    {
        var list = Owner.GetComponent<PlayerActionEntity>().VisionaryActions;
        list.Add(new SwitchControllerVAction(this, VActionIcon));
    }
    public virtual void LoseControl()
    {
        if (Owner)
        {
            var list = Owner.GetComponent<PlayerActionEntity>().VisionaryActions;
            list.OfType<SwitchControllerVAction>().ToList().RemoveAll(x => x.entity = this);
        }
    }
}