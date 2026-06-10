using Entity;
using ItemTags;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootHandler : SerializedMonoBehaviour
{
    public ItemStack stack;
    public GameObject assaulter;
    public GameObject target;
    private bool ContinuousShoot;
    public GameObject DotFeedback;
    public void FixedUpdate()
    {
        if (ContinuousShoot)
        {
            SingleShoot();
        }
    }
    public void Initialize(ItemStack stack, GameObject assaulter, GameObject target = null)
    {
        this.stack = stack;
        this.assaulter = assaulter;
        this.target = target;
    }

    /*
     * Shoot:玩家射擊動作 投射物看方向
     */
    public void SingleShoot()
    {
        if (!stack.isOnCooldown() && stack.definition is IShootable shootable && shootable.CanShoot(stack, assaulter)) shootable.Shoot(stack, assaulter);
    }
    public void StartContinuousShoot()
    {
        ContinuousShoot = true;
    }
    public void StopContinuousShoot()
    {
        ContinuousShoot = false;
    }
    /*
     * Toss:玩家投擲動作 投射物看落點
     */
    public void Toss(Vector2 destination, GameObject projectile, GameObject assaulter, Action<GameObject> instantiateacton = null)
    {
        var go = CreateTossedProjectile(projectile, destination, assaulter);
        instantiateacton(go);
    }
    public void LinearToss(int amount, Vector2 center, float deltadistance, GameObject projectile, GameObject assaulter, Action<GameObject> instantiateacton = null)
    {
        foreach (var pos in GetLinearPos(center, deltadistance, amount))
        {
            var go = CreateTossedProjectile(projectile, pos, assaulter);
            instantiateacton(go);
        }
    }
    public void CircularToss(int amount, Vector2 center, float deltaangular, GameObject projectile, GameObject assaulter, Action<GameObject> instantiateacton = null)
    {
        foreach (var pos in GetCircularPos(center, deltaangular, amount))
        {
            var go = CreateTossedProjectile(projectile, pos, assaulter);
            instantiateacton(go);
        }
    }
    /*
     * Throw:玩家投擲動作 投射物看方向
     */
    public void Throw(Vector2 direction, GameObject projectile, GameObject assaulter, Action<GameObject> instantiateacton = null)
    {
        var go = CreateShootedProjectile(projectile, direction, assaulter);
        instantiateacton?.Invoke(go);
    }
    public void CircularThrow(int amount, Vector2 center, float deltaangular, GameObject projectile, GameObject assaulter, Action<GameObject> instantiateacton = null)
    {
        foreach (var pos in GetCircularPos(center, deltaangular, amount))
        {
            var go = CreateShootedProjectile(projectile, pos, assaulter);
            instantiateacton(go);
        }
    }
    /*
     * 函數
     */
    public virtual GameObject CreateShootedProjectile(GameObject GameObjectThrowOut, Vector2 direction, GameObject assaulter)
    {
        var n = direction.normalized;
        var projectile = Instantiate(GameObjectThrowOut, transform.position, Quaternion.identity);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = n * 15;
        if (projectile.GetComponent<IHasAssaulter>() != null) projectile.GetComponent<IHasAssaulter>().Assaulter = assaulter;
        return projectile;
    }
    public virtual GameObject CreateTossedProjectile(GameObject GameObjectThrowOut, Vector2 direction, GameObject assaulter)
    {
        var n = direction.normalized;
        var projectile = Instantiate(GameObjectThrowOut, transform.position, Quaternion.identity);
        projectile.GetComponent<Rigidbody2D>().linearVelocity = n * 15;
        projectile.GetComponent<TossedEntity>().FlyingTime = (int)Mathf.Max(0, direction.magnitude - 2) * 3;
        if (projectile.GetComponent<IHasAssaulter>() != null) projectile.GetComponent<IHasAssaulter>().Assaulter = assaulter;
        return projectile;
    }
    public static IEnumerable<Vector2> GetLinearPos(Vector2 center, float direction, int amount)
    {
        Vector2 n = Quaternion.Euler(0, 0, 90) * center;
        for (int i = 0; i < amount; i++)
        {
            var fix = direction * (-0.5f + i / (amount - 1f));
            yield return center + fix * n;
        }
    }
    public static IEnumerable<Vector2> GetCircularPos(Vector2 center, float totalAngle, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            var angle = totalAngle * (-0.5f + i / (amount - 1f));
            yield return Quaternion.Euler(0, 0, angle) * center;
        }
    }
    public static ShootHandler Get(GameObject go)
    {
        return go.transform.Find("ShootHandler").GetComponent<ShootHandler>();
    }
}
