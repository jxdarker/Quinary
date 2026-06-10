using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IOnAttack
{
    public void OnAttack(GameObject assaulter, GameObject victim);
}
