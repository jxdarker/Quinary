using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using TExtended;

public class PointElectrocutionSource : MonoBehaviour
{
    private void OnDestroy()
    {
        CoveringTilemap.Instance.ElectrocutionSources.Remove(gameObject);
    }
}
