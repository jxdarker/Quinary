using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DischargeHandler : MonoBehaviour
{
    public GameObject Feedback;
    public void StartDischarge(ItemStack stack, GameObject player, GameObject feedback)
    {
        Feedback = Instantiate(feedback, transform.position, Quaternion.Euler(0, 0, player.ObjToRotZ() - 90), player.transform);
    }
    public void StopDischarge(ItemStack stack, GameObject player)
    {
        Destroy(Feedback);
    }
    public static DischargeHandler Get(GameObject go)
    {
        return go.transform.Find("DischargeHandler").GetComponent<DischargeHandler>();
    }
}
