using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICraftStation
{
    public ItemStorage GetStorage(int index);
    public GameObject GetFacility() => null;
}
