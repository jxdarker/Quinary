using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllableMoveEntity : MoveEntity
{
    public override void FixedUpdate()
    {
        var ie = GetComponent<ControllableEntity>();

        Move(ie.MovingDirection);
        RecalculateDrag();

        //CheckIfFalling();
        CheckOnStandOnFluid();
        CheckOnStandInGas();
        CheckOnStandOnTrap();
    }
}
