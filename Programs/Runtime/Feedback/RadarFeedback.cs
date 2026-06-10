using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;
public class RadarFeedback : MonoBehaviour
{
    public GameObject TrapInfo;
    void FixedUpdate()
    {
        transform.position = GameManager.Instance.Player.transform.position;
        transform.MMDestroyAllChildren();

        List<Collider2D> results = new();
        ContactFilter2D cf = new() { useTriggers = true, minDepth = -1};
        Physics2D.OverlapCircle(transform.position, 10, cf, results);
        foreach (var result in results)
        {
            if (result.GetComponent<Trap>() != null)
            {
                Instantiate(TrapInfo, result.transform.position, Quaternion.identity, transform);
            }
        }
    }
}