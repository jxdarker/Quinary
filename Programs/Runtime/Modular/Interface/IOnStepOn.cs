using UnityEngine;
using UnityEngine.Tilemaps;

public interface IOnStepOn
{
    public void OnStepOn(GameObject assaulter, GameObject victim, Tile tile);
}
