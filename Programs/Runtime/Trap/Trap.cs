using CharlieMadeAThing.NeatoTags.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Trap : MonoBehaviour
{
    public TrapModeFlag TrapMode;
    public bool NotTriggerOnSneaking;
    public float Cooldown;
    private float _counter;
    void FixedUpdate()
    {
        if (_counter > 0) _counter -= Time.fixedDeltaTime;
        Vector3 trapPosition = transform.position;
        Vector3[] offsets = new Vector3[]
        {
            new Vector3(-0.25f, -0.25f, 0), // Bottom left
            new Vector3(0.25f, -0.25f, 0),  // Bottom right
            new Vector3(-0.25f, 0.25f, 0),  // Top left
            new Vector3(0.25f, 0.25f, 0)    // Top right
        };

        bool isCoveringTilePresent = false;

        foreach (Vector3 offset in offsets)
        {
            Vector3 tilePosition = trapPosition + offset;
            Vector3Int cellPosition = MapManager.Instance.covering.WorldToCell(tilePosition);

            if (MapManager.Instance.covering.GetTile(cellPosition) != null)
            {
                isCoveringTilePresent = true;
                break;
            }
        }

        if (isCoveringTilePresent)
        {
            OnTrapSoaked();
        }

    }
    public virtual void OnStepOn(GameObject entity)
    {
        if (_counter <= 0)
        {
            if (TrapMode.HasFlag(TrapModeFlag.DetonateByPlayer) && entity.HasTag("Player"))
            {
                if(!(entity.GetComponent<PlayerInputEntity>().Ctrl && NotTriggerOnSneaking))
                {
                    OnTrigger(entity);
                    _counter = Cooldown;
                }
            }
            else if (TrapMode.HasFlag(TrapModeFlag.DetonateByEntity) && entity.CompareTag("Enemy"))
            {
                OnTrigger(entity);
                _counter = Cooldown;
            }
        }
    }
    public virtual void OnTrigger(GameObject entity)
    {
        GetComponent<PlayMakerFSM>().FsmVariables.GetFsmGameObject("TriggerEntity").Value = entity;
        GetComponent<PlayMakerFSM>().SendEvent("OnTrapTrigger");
    }
    public virtual void OnTrapSoaked()
    {
        Destroy(gameObject);
    }
}
