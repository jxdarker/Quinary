using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Behavior;
using UnityEngine;

public static class WorldUtilities
{
    public static void ApplyDamageInRadius(Vector3 Position, Vector2 Direction, Sector Sector, GameObject Exclude = null, ItemStack Stack = null, Action<ItemStack, GameObject, Collider2D> OnHit = null)
    {
        List<Collider2D> inCircle = new();
        Physics2D.OverlapCircle(Position, 2, PhysicsUtilities.DontUseTrigger, inCircle);
        var inAngle = inCircle.Where(x => Vector2.Angle(Direction, x.transform.position - Position) < Sector.Angle / 2);

        foreach (var c in inAngle)
        {
            if (c.gameObject != Exclude && OnHit != null) OnHit(Stack, Exclude, c);
        }
    }
}
