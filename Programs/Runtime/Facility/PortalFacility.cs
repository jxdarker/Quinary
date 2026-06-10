using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalFacility : MonoBehaviour
{
    public PortalFacility ToPortalFacility;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            collision.transform.position = ToPortalFacility.transform.position + (Vector3)ToPortalFacility.gameObject.ObjToDir() * -1;
        }
    }
}
