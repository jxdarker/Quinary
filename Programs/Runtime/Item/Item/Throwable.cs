using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Throwable : ItemDefinition, IThrowable, IQuickSlotUsable
{
    public int ThrowingDelay;
    public GameObject GameObjectThrowOut;

    public virtual void UseStart(ItemStack stack, GameObject player)
    {
        var ClickPos = player.GetComponent<PlayerInputEntity>().MouseWorldPos;
        if (!stack.tags.HasTag<ThrowingTag>()) stack.tags.Add(new ThrowingTag());
        var tag = stack.tags.GetTag<ThrowingTag>();
        tag.Vertex = ClickPos;
    }
    public virtual void UseEnd(ItemStack stack, GameObject player)
    {
        var ClickPos = player.GetComponent<PlayerInputEntity>().MouseWorldPos;
        var tag = stack.tags.GetTag<ThrowingTag>();
        Throw(stack, ClickPos, player);
    }
    public IEnumerator Throw(ItemStack stack, Vector2 dir, GameObject shooter)
    {
        /*ref int cooldown = ref shooter.GetComponent<ActionEntity>().UseCooldown;

        if (cooldown > 0) return;
        CreateProjectile(stack, vertex - start, dest - vertex, shooter);
        cooldown = ThrowingDelay;*/
        yield return null;
    }
    public virtual GameObject CreateProjectile(ItemStack stack, Vector2 direction, Vector2 force, GameObject shooter)
    {
        var n = direction.normalized;
        var startpos = new Vector3(n.x, n.y, 0) * 2;
        var projectile = Instantiate(GameObjectThrowOut, shooter.transform.position + startpos, Quaternion.identity);
        projectile.GetComponent<Rigidbody2D>().AddForce(direction * 18f);
        projectile.GetComponent<ThrowedEntity>().Force = force * 0.5f;
        projectile.GetComponent<ThrowedEntity>().turnTime = 20;
        return projectile;
    }
}
