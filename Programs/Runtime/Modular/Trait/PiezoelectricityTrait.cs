using System.Collections.Generic;
using UnityEngine;

public class PiezoelectricityTrait : Trait, IOnDefense
{
    public float TransformRatio;
    public void OnDefense(GameObject assaulter, GameObject victim, DamageSource source)
    {
        victim.GetComponent<PlayerStatus>().UpdatePower(Mathf.RoundToInt(source.amount * TransformRatio));
    }
}
