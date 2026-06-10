using MoreMountains.Tools;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using static MoreMountains.Tools.MMSoundManager;

public partial class ClientController : MonoBehaviour
{
    public static ClientController Instance;
    void Start()
    {
        Instance = this;
    }
    public GameObject ControllingEntity;
    /*
     * ±±®Ó≈v
     */
    public void EndControl()
    {
        var oldentity = ControllingEntity;
        oldentity.GetComponent<ControllableEntity>().OnEndControl();


        oldentity.GetComponent<ControllableEntity>().InputAction.DeactivateInput();
        oldentity.GetComponent<ControllableEntity>().InputAction.enabled = false;
        ControllingEntity = null;
    }
    public void StartControl(ControllableEntity entity)
    {
        CameraController.Instance.cm.Target.TrackingTarget = entity.transform;
        entity.InputAction.enabled = true;

        ControllingEntity = entity.gameObject;

        entity.OnBeginControl();
    }

    public void SwitchControl(ControllableEntity entity)
    {
        EndControl();
        StartControl(entity);
    }

    public void SwitchControlToPlayer() => SwitchControl(GameManager.Instance.Player.GetComponent<PlayerInputEntity>());
}
