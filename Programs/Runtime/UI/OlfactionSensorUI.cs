using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OlfactionSensorUI : MonoBehaviour
{
    public void FixedUpdate()
    {
        if (GameManager.Instance.Player)
        {
            var po = GameManager.Instance.Player.GetComponent<PlayerSense>();
            foreach (OdorType ot in Enum.GetValues(typeof(OdorType)))
            {
                var parent = transform.GetChild((int)ot);
                parent.GetChild(0).localScale = new Vector3(po.Intensity[ot] / 100.0f, po.Intensity[ot] / 100.0f, 1);
                parent.GetChild(1).localScale = new Vector3(po.Fatigue[ot] / 100.0f, po.Fatigue[ot] / 100.0f, 1);
            }
        }
    }
}
