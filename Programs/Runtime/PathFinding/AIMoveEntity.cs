using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIMoveEntity : MoveEntity
{
    private Seeker seeker;

    public Vector3 Destination;
    private Vector3 NextDestination;

    public Path path;

    public float nextWaypointDistance = 3;

    protected int currentWaypoint = 0;

    public bool IsPendingPath;
    public bool IsArrived;
    public FacingModeEnum FacingMode;

    public Vector3 MovingDirection;
    public float UpdatePerTime = 1;
    private float _timeCounter;
    public override void Start()
    {
        base.Start();
        seeker = GetComponent<Seeker>();
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate(); //計算摩擦力等等

        if (path != null && path.IsDone() && !IsArrived)
        {
            while (true)
            {
                float distanceToWaypoint = Vector3.Distance(transform.position, path.vectorPath[currentWaypoint]);
                if (distanceToWaypoint < nextWaypointDistance)
                {
                    if (currentWaypoint + 1 < path.vectorPath.Count)
                    {
                        currentWaypoint++;
                    }
                    else
                    {
                        OnArrive();
                        break;
                    }
                }
                else
                {
                    break;
                }
            }

            MovingDirection = (path.vectorPath[currentWaypoint] - transform.position).normalized;

            Move(MovingDirection);
            Rotate();
        }

        if (_timeCounter > UpdatePerTime)
        {
            _timeCounter = 0;
            Destination = NextDestination;
            SetPath();
        }
        else _timeCounter += Time.fixedDeltaTime;
    }
    public override void Move(Vector2 direction)
    {
        var act = gameObject.GetComponent<ActionEntity>();
        var pos = Liquid.WorldToCell(transform.position);
        var tile = Liquid.GetTile(pos);
        var ff = 1f;

        var factor = act ? act.GetCurrentMoveStatus() switch
        {
            MoveStatusEnum.Run => 1,
            MoveStatusEnum.Walk => 0.7f,
            MoveStatusEnum.Stalk => 0.4f,
            _ => 0f
        } : 1f;

        if (tile is CoveringTile f) ff *= f.Friction * f.VelocityFactor;
        GetComponent<Rigidbody2D>().AddForce(5f * ff * BaseSpeed * factor * direction.normalized);
    }
    /*
     * 尋路相關
     */
    public void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
            IsPendingPath = false;
            IsArrived = false;
        }
    }
    public void OnArrive()
    {
        IsArrived = true;
        currentWaypoint = 0;
    }
    public void SetMoveAction(Vector3 dest, FacingModeEnum Mode, float Rotation)
    {
        NextDestination = dest;
        FacingMode = Mode;
        if (FacingMode == FacingModeEnum.Custom) transform.rotation = Quaternion.Euler(0, 0, Rotation);
    }
    public void SetRotationOnly(float Rotation)
    {
        FacingMode = FacingModeEnum.Custom;
        transform.rotation = Quaternion.Euler(0, 0, Rotation);
    }
    public void SetPath()
    {
        IsPendingPath = true;
        seeker.StartPath(transform.position, Destination, OnPathComplete);
    }
    public void Stop()
    {
        currentWaypoint = 0;
        IsArrived = true;
        path = null;
    }

    /*
     * 轉向相關
     */
    public void Rotate()
    {
        if (FacingMode == FacingModeEnum.SameAsVelocity)
        {
            transform.rotation = Quaternion.Euler(0, 0, rigidbody.linearVelocity.DirToRotZ());
        }
    }

    /*
     * Enum
     */
    public enum FacingModeEnum
    {
        SameAsVelocity,
        Custom,
    }
}
