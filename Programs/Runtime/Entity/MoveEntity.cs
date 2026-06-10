using UnityEngine;
using UnityEngine.Tilemaps;
using System.Linq;
using System.Collections.Generic;
using System;

[DisallowMultipleComponent]
public class MoveEntity : MonoBehaviour
{
    public bool IsFlying;
    protected static Tilemap Floor => MapManager.Instance.floor;
    protected static Tilemap Liquid => MapManager.Instance.covering;
    protected Tilemap Gas => MapManager.Instance.gas;
    public float BaseSpeed = 6f;
    public float BaseDrag = 2f;
    protected new Rigidbody2D rigidbody;
    public event Action<Vector3> OnStandOnTrap;

    public virtual void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }
    public virtual void FixedUpdate()
    {
        RecalculateDrag();
        //if (!IsFlying) CheckIfFalling();
        if (!IsFlying) CheckOnStandOnFluid();
        if (!IsFlying) CheckOnStandOnTrap();
        CheckOnStandInGas();
    }
    public virtual void Move(Vector2 direction)
    {
        var pos = Liquid.WorldToCell(transform.position);
        var tile = Liquid.GetTile(pos);
        var ff = 1f;
        if (tile is CoveringTile f) ff *= f.Friction * f.VelocityFactor;
        rigidbody.AddForce(5f * ff * BaseSpeed * direction.normalized);
    }
    public virtual void RecalculateDrag()
    {
        rigidbody.linearDamping = BaseDrag * GetTerrainFrictionFactor(IsFlying);
    }
    protected float GetTerrainFrictionFactor(bool IsFlying)
    {
        if (IsFlying) return 1;
        var pos = Liquid.WorldToCell(transform.position);
        var tile = Liquid.GetTile(pos);
        if (tile is CoveringTile f) return f.Friction;
        else return 1;
    }
    public virtual float GetSpeed()
    {
        return BaseSpeed;
    }
    public virtual float GetDrag()
    {
        return BaseSpeed;
    }
    /*
     * 函數
     */
    public virtual void CheckIfFalling()
    {
        if (IsOnFloor(transform.position))
        {
            GetComponent<HealthEntity>()?.Damage(new DamageSource(DamageType.Blunt, 1000, DamageSourceFlags.Inevitable));
        }
    }
    public virtual void CheckOnStandOnFluid()
    {
        var pos = Liquid.WorldToCell(transform.position);
        var tile = Liquid.GetTile(pos);
        if (tile is CoveringTile f)
        {
            foreach (var effect in f.StandProlongEffects)
            {
                GetComponent<EffectableEntity>()?.ProlongEffect(effect);
            }
        }
    }
    public virtual void CheckOnStandInGas()
    {
        var pos = Gas.WorldToCell(transform.position);
        var tile = Gas.GetTile(pos);
        if (tile is GasTile f)
        {
            foreach (var effect in f.StandProlongEffects)
            {
                GetComponent<EffectableEntity>()?.ProlongEffect(effect);
            }
        }
    }
    public virtual void CheckOnStandOnTrap()
    {
        var filter = new ContactFilter2D
        {
            useTriggers = true
        };
        List<Collider2D> list = new();
        Physics2D.OverlapPoint(transform.position, filter, list);
        var trap = list.Where(x => x.GetComponent<Trap>()).FirstOrDefault();
        if (trap) trap.GetComponent<Trap>().OnStepOn(gameObject);
    }
    public static bool IsOnFloor(Vector3 position)
    {
        return Floor.HasTile(position.RoundToInt());
    }
    public static bool IsClipping(GameObject gameObject)
    {
        var list = new List<Collider2D>();
        return CheckCollision(gameObject, PhysicsUtilities.DefaultAndWall, list);
    }
    public static bool CheckCollision(GameObject gameObject, ContactFilter2D filter, List<Collider2D> results)
    {
        var colliders = gameObject.GetComponentsInChildren<Collider2D>().Where(x => !x.isTrigger);

        foreach (var c in colliders)
        {
            c.Overlap(filter, results);

            results.RemoveAll(col => JustContact(c, col)); //重疊不行，只是接觸到可以

            if (results.Count > 0)
            {
                results.Clear();
                return true; // 若有重疊，則返回 true
            }
        }
        results.Clear();
        return false; // 如果所有檢查都沒有發現碰撞，返回 false
    }
    public static bool CheckCollision(Vector2 targetPos, float radius, ContactFilter2D filter, List<Collider2D> results)
    {
        int count = Physics2D.OverlapCircle(targetPos, radius, filter, results);
        return count == 0;
    }
    private static bool JustContact(Collider2D a, Collider2D b)
    {
        ColliderDistance2D distance = Physics2D.Distance(a, b);
        return !distance.isOverlapped;
    }
}