using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OdorEffectTile : Tile
{
    public bool Flammable;
    public List<OdorSource> Odors = new();

    public List<EffectInstance> StandProlongEffects = new();
    public virtual void OnStand(GameObject drenchable)
    {
        var effectable = drenchable.GetComponent<EffectableEntity>();
        if (effectable != null)
        {
            foreach (var eff in StandProlongEffects)
            {
                effectable.ProlongEffect(eff);
            }
        }
    }
}
