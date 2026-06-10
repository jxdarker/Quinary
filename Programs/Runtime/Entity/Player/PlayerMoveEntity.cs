using Parts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveEntity : ControllableMoveEntity
{
    PlayerInputEntity ie;
    PlayerActionEntity act;
    PlayerInventory inv;
    PlayerStatus status;
    private float _tempSpeedModifier;
    public override void Start()
    {
        base.Start();
        ie = GetComponent<PlayerInputEntity>();
        act = GetComponent<PlayerActionEntity>();
        inv = GetComponent<PlayerInventory>();
        status = GetComponent<PlayerStatus>();
        inv.EquipmentStorage.OnStorageChange += RecalculateSpeedModifier;
        inv.ContainerStorage.OnStorageChange += RecalculateSpeedModifier;
        inv.OnInventoryChange += RecalculateSpeedModifier;

        RecalculateSpeedModifier();
    }
    public override void FixedUpdate()
    {
        var ismove = ie.MovingDirection != Vector2.zero;
        if (ismove)
        {
            if (ie.Shift) act.PlayerWant = MoveStatusEnum.Run;
            else if (ie.Ctrl) act.PlayerWant = MoveStatusEnum.Stalk; 
            else act.PlayerWant = MoveStatusEnum.Walk;
        }
        else act.PlayerWant = MoveStatusEnum.None;


        Move(ie.MovingDirection);
        RecalculateDrag();

        if (!IsFlying) CheckIfFalling();
        if (!IsFlying) CheckOnStandOnFluid();
        if (!IsFlying) CheckOnStandInGas();
        if (!IsFlying) CheckOnStandOnTrap();

        var animator = GetComponent<Animator>();
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Run") && act.IsRunning())
        {
            animator.SetTrigger("Run");
        }
        else if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle") && !act.IsMoving())
        {
            animator.SetTrigger("Idle");
        }
        else if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Walk") && (act.IsStalking() || act.IsWalking()))
        {
            animator.SetTrigger("Walk");
        }
    }
    public override void Move(Vector2 direction)
    { 
        if (!act.IsMoving()) return;
        var morph = inv.FeetMorph;

        var Speed = (inv.IsFeetMorph, act.GetCurrentMoveStatus()) switch
        {
            (true, _) => morph.VelocityModifier,
            (false, MoveStatusEnum.Run) => 1,
            (false, MoveStatusEnum.Walk or MoveStatusEnum.Stalk) => 0.7f,
            _ => 0f
        };

        GetComponent<Rigidbody2D>().AddForce(_tempSpeedModifier * Speed  * direction.normalized);
    }
    public override void RecalculateDrag()
    {
        var morph = inv.FeetMorph;
        GetComponent<Rigidbody2D>().linearDamping = GetPlayerFrictionFactor(act.IsMoving()) * GetTerrainFrictionFactor(inv.IsFeetMorph && morph.Flying);
    }
    protected float GetPlayerFrictionFactor(bool IsMoving)
    {
        var morph = inv.FeetMorph;

        return (IsMoving, inv.IsFeetMorph) switch
        {
            (true, true) => morph.KineticFrictionModifier,
            (true, false) => 2f,
            (false, true) => morph.StaticFrictionModifier,
            (false, false) => 8f
        };
    }
    public void RecalculateSpeedModifier()
    {
        var legs = inv.Legs?.definition as Legs;
        _tempSpeedModifier = legs?.GetBaseSpeed(inv.Legs) ?? 0 + status.Agility * 4 + inv.GetMoveSpeedModifier() * 3;
    }
}
