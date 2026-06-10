using FOW;
using UnityEngine;

public class HiderEntity : MonoBehaviour
{
    public void OnReveal(GameObject witness)
    {
        GetComponent<PlayMakerFSM>().FsmVariables.GetFsmGameObject("Witness").Value = witness;
        GetComponent<PlayMakerFSM>().SendEvent("OnReveal");
    }
    public void OnHide(GameObject witness)
    {
        GetComponent<PlayMakerFSM>().FsmVariables.GetFsmGameObject("Witness").Value = witness;
        GetComponent<PlayMakerFSM>().SendEvent("OnHide");
    }
}
