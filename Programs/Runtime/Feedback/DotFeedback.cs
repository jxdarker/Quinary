using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DotFeedback : MonoBehaviour
{
    public bool Infrared;
    public void FixedUpdate()
    {
        Physics2D.queriesHitTriggers = false;
        var player = GameManager.Instance.Player;
        var dir = player.ObjToDir();
        var start = player.transform.position;
        var result = Physics2D.Raycast(start, dir, 100, LayerMask.GetMask("Default", "Wall", "Door", "Bunker"));
        transform.position = result.point;
        Physics2D.queriesHitTriggers = true;
    }
}