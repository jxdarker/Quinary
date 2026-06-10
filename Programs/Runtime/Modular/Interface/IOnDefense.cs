using UnityEngine;

public interface IOnDefense
{
    public void OnDefense(GameObject assaulter, GameObject victim, DamageSource source);
}
