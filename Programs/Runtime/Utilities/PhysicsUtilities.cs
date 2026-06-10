using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PhysicsUtilities
{
    public static ContactFilter2D UseTrigger = new() { useTriggers = true };
    public static ContactFilter2D DontUseTrigger = new() { useTriggers = false };
    public static ContactFilter2D ExceptWall = new() { useTriggers = false, layerMask = ~LayerMask.GetMask("Wall") };
    public static ContactFilter2D DefaultAndWall = new() { useTriggers = false, layerMask = LayerMask.GetMask("Default", "Wall") };
    public static ContactFilter2D Default = new() { useTriggers = false, layerMask = LayerMask.GetMask("Default") };
    public static ContactFilter2D Entity = new() { useTriggers = false, layerMask = LayerMask.GetMask("Entity") };
    public static ContactFilter2D Projectile = new() { useLayerMask = true, useTriggers = true, layerMask = LayerMask.GetMask("Projectile") };
}
