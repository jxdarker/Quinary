using Effects;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ActionEntity : SerializedMonoBehaviour
{
    public event Action OnStartProgressAction;
    public event Action<float> OnTickProgressAction;
    public event Action OnEndProgressAction;
    public bool IsInProgress;

    public MoveStatusEnum ProgressMoveLimit;
    public MoveStatusEnum PlayerWant;

    public Coroutine ProceedingActionCoroutine = null;
    /*
     * States
     */

    public void TryStartAction(IEnumerator enumerator, MoveStatusEnum maxMoveStatus = MoveStatusEnum.Run)
    {
        if (ProceedingActionCoroutine != null) return;

        IsInProgress = true;
        ProgressMoveLimit = maxMoveStatus;
        ProceedingActionCoroutine = StartCoroutine(ya(enumerator));

        IEnumerator ya(IEnumerator enumerator)
        {
            yield return enumerator;
            CancelProgressAction();
        }
    }
    public void TryStartProgressAction(float progressTime, Action action, bool canInterrupt, bool canCancel, MoveStatusEnum maxMoveStatus = MoveStatusEnum.Run)
    {
        if (ProceedingActionCoroutine != null) return;
        ProceedingActionCoroutine = StartCoroutine(ya());
        OnStartProgressAction();
        IEnumerator ya()
        {
            IsInProgress = true;
            ProgressMoveLimit = maxMoveStatus;
            var time = 0f;
            while (time <= progressTime)
            {
                time += Time.deltaTime;
                OnTickProgressAction(time / progressTime);
                yield return null;
            }
            action();
            CancelProgressAction();
        }
    }
    public void CancelProgressAction()
    {
        StopCoroutine(ProceedingActionCoroutine);
        OnEndProgressAction?.Invoke();
        IsInProgress = false;
        ProgressMoveLimit = MoveStatusEnum.Run;
        ProceedingActionCoroutine = null; //執行完要設為null
    }
    public void TryInterruptAction()
    {
        StopCoroutine(ProceedingActionCoroutine);
        ProceedingActionCoroutine = null;
    }
    public MoveStatusEnum GetCurrentMoveStatus()
    {
        var limit = GetCurrentMoveStatusLimit();
        return PlayerWant > limit ? limit : PlayerWant;
    }
    public MoveStatusEnum GetCurrentMoveStatusLimit()
    {
        var ator = GetComponent<Animator>();
        var limit = MoveStatusEnum.Run;
        if (ator)
        {
            if (ator.GetCurrentAnimatorStateInfo(0).IsName("Block"))
            {
                limit = MoveStatusEnum.Walk;
            }
        }
        if (IsInProgress) limit = limit < ProgressMoveLimit ? limit : ProgressMoveLimit;

        var ee = GetComponent<EffectableEntity>();
        if (ee)
        {
            foreach (var eff in ee.EffectList)
            {
                if (eff.effect is StatusModifyEffect sme)
                {
                    limit = limit < sme.MoveLimit ? limit : sme.MoveLimit;
                }
            }
        }

        return limit;
    }
    public bool IsRunning()
    {
        return GetCurrentMoveStatus() == MoveStatusEnum.Run;
    }
    public bool IsWalking()
    {
        return GetCurrentMoveStatus() == MoveStatusEnum.Walk;
    }
    public bool IsStalking()
    {
        return GetCurrentMoveStatus() == MoveStatusEnum.Stalk;
    }
    public bool IsMoving()
    {
        return GetCurrentMoveStatus() != MoveStatusEnum.None;
    }
    public static bool CanDoAction(GameObject gameObject)
    {
        return gameObject.GetComponent<ActionEntity>().ProceedingActionCoroutine == null;
    }
}
