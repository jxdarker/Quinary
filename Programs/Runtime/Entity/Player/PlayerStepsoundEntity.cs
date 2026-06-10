using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStepsoundEntity : StepsoundEntity
{
    public bool TriggerBehaviorTreeEvent;
    public bool Stepsound;
    private GameObject _feedbackInstance;
    void Start()
    {
        GetComponent<PlayerInventory>().OnInventoryChange += RecalculateStepsound;
    }
    public override void FixedUpdate()
    {
        var player = GetComponent<PlayerActionEntity>();

        var speed = GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        var time = 2.5f / GetComponent<Rigidbody2D>().linearVelocity.magnitude;

        if (Stepsound)
        {
            if (_counter > time)
            {
                WorldFeedbackController.Instance.PlayStepSound(transform.position, speed > RunThresholdSpeed, player?.IsStalking() ?? false, TriggerBehaviorTreeEvent);
                _counter = 0;
            }
            _counter += Time.fixedDeltaTime;
        }
    }
    void RecalculateStepsound()
    {
        var player = GetComponent<PlayerInventory>();
        if (player.IsFeetMorph)
        {
            Stepsound = false;
            if(_feedbackInstance) Destroy(_feedbackInstance);
        }
        else
        {
            Stepsound = true;
            if (player.FeetMorph?.Feedback) _feedbackInstance = Instantiate(player.FeetMorph.Feedback, transform.position, Quaternion.identity, transform);
        }
    }
}
