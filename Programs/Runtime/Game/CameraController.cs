using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.UI;
using MoreMountains.Tools;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance;

    public Camera targetCamera;
    public CinemachineCamera cm;
    public Vector2 Offset;
    public Image Reticle;

    public GameObject Background;
    private Vector3 _backgroundOriginPos;
    public int Magnification = 20;

    public void Start()
    {
        Instance = this;
        if (Background) _backgroundOriginPos = Background.transform.position;
    }

    public void Update()
    {
        if (GameManager.Instance.Player)
        {
            var p = GameManager.Instance.Player.GetComponent<PlayerInputEntity>().MousePos;
            var x = (p.x / Screen.width) - 0.5f;
            var y = (p.y / Screen.height) - 0.5f;
            var rot = GameManager.Instance.Player.transform.rotation.eulerAngles.z;
            var afterRot = MMMaths.RotateVector2(new Vector2(x * Magnification, y * Magnification), -rot);
            cm.GetComponentInChildren<CinemachinePositionComposer>().TargetOffset = MMMaths.Vector2ToVector3(afterRot);
        }
    }

    public void LateUpdate()
    {
        if (ClientController.Instance.ControllingEntity)
        {
            var ce = ClientController.Instance.ControllingEntity.GetComponent<AbstractEntitySense>();
            var deltaPos = ce.transform.position - _backgroundOriginPos;
            if (Background) Background.transform.position = _backgroundOriginPos + deltaPos * 0.2f;

            //ClientController.Instance.BlackFOV.GetComponent<MeshFilter>().mesh = ce.GetVisionMesh();
        }
    }

    public void SetVisibleLayer(VisibleType visible)
    {
        var mask = targetCamera.cullingMask;
        if (visible.HasFlag(VisibleType.Infrared)) mask |= LayerMask.GetMask("Infrared");
        else mask &= ~LayerMask.GetMask("Infrared");
        if (visible.HasFlag(VisibleType.Ultraviolet)) mask |= LayerMask.GetMask("Ultraviolet");
        else mask &= ~LayerMask.GetMask("Ultraviolet");
        if (visible.HasFlag(VisibleType.Soul)) mask |= LayerMask.GetMask("Soul");
        else mask &= ~LayerMask.GetMask("Soul");

        targetCamera.cullingMask = mask;
    }
    public void Initialize(Transform player)
    {
        cm.Target.TrackingTarget = player;
    }
}
