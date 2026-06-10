using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadFeedbackEntity : MonoBehaviour
{
    public GameObject Corpse;
    public bool DisableOriginGameObject;
    public bool DestroyGameObject = true;
    public void Start()
    {
        GetComponent<HealthEntity>().OnDead += OnDead;
    }
    public void OnDestroy()
    {
        GetComponent<HealthEntity>().OnDead -= OnDead;
    }
    public virtual void OnDead()
    {
        if (DisableOriginGameObject) gameObject.SetActive(false);
        if (DestroyGameObject) Destroy(gameObject);
        if (Corpse) Instantiate(Corpse, transform.position, transform.rotation, MapManager.Instance.Root);
        GetComponent<PlayMakerFSM>()?.SendEvent("OnDead");
    }
}
