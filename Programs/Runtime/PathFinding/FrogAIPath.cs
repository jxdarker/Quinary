using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrogAIPath : AIPath
{
    private float _counter;
    public override void FinalizeMovement(Vector3 nextPosition, Quaternion nextRotation)
    {
        if (enableRotation) FinalizeRotation(nextRotation);
        FinalizePosition(nextPosition);
    }
    void FinalizeRotation(Quaternion nextRotation)
    {
        simulatedRotation = nextRotation;
        if (updateRotation)
        {
            if (rigid != null) rigid.MoveRotation(nextRotation);
            else if (rigid2D != null) rigid2D.MoveRotation(nextRotation.eulerAngles.z);
            else tr.rotation = nextRotation;
        }
    }
    void FinalizePosition(Vector3 nextPosition)
    {
        // Use a local variable, it is significantly faster
        Vector3 currentPosition = simulatedPosition;
        bool positionDirty1 = false;

        if (controller != null && controller.enabled && updatePosition)
        {
            // Use CharacterController
            // The Transform may not be at #position if it was outside the navmesh and had to be moved to the closest valid position
            tr.position = currentPosition;
            controller.Move((nextPosition - currentPosition) + accumulatedMovementDelta);
            // Grab the position after the movement to be able to take physics into account
            // TODO: Add this into the clampedPosition calculation below to make RVO better respond to physics
            currentPosition = tr.position;
            if (controller.isGrounded) verticalVelocity = 0;
        }
        else
        {
            // Use Transform, Rigidbody, Rigidbody2D or nothing at all (if updatePosition = false)
            float lastElevation;
            movementPlane.ToPlane(currentPosition, out lastElevation);
            currentPosition = nextPosition + accumulatedMovementDelta;

            // Position the character on the ground
            if (usingGravity) currentPosition = RaycastPosition(currentPosition, lastElevation);
            positionDirty1 = true;
        }

        // Clamp the position to the navmesh after movement is done
        bool positionDirty2 = false;
        currentPosition = ClampToNavmesh(currentPosition, out positionDirty2);

        // Assign the final position to the character if we haven't already set it (mostly for performance, setting the position can be slow)
        if ((positionDirty1 || positionDirty2) && updatePosition && Move())
        {
            if (rigid2D != null)
            {
                rigid2D.MovePosition(currentPosition);
            }
            else tr.position = currentPosition;
        }

        accumulatedMovementDelta = Vector3.zero;
        simulatedPosition = currentPosition;
        UpdateVelocity();
    }
    public bool Move()
    {
        _counter += Time.fixedDeltaTime;
        if (_counter > 0.5f)
        {
            _counter = 0;
            return false;
        }
        else if (_counter > 0.2f) return true;
        else return false;
    }
}
