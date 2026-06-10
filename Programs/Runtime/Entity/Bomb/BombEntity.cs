using MoreMountains.Feedbacks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
public class BombEntity : TossedEntity
{
	public DetonateModeFlag DetonateMode;
	[ShowIf("@DetonateMode.HasFlag(DetonateModeFlag.DetonateOnCountdownFinish)")]
	public float DetonateTime = 5f;

	public GameObject DetonateFeedback;
	public Sprite ActionIcon;
	private VisionaryAction _vaction;
    public void Start()
    {
        if (DetonateMode.HasFlag(DetonateModeFlag.ManualDetonate))
        {
			_vaction = new DetonateVAction(this, ActionIcon);
			Assaulter?.GetComponent<PlayerActionEntity>()?.VisionaryActions.Add(_vaction);
		}
	}
	public void OnDestroy()
    {
		if(_vaction != null) Assaulter?.GetComponent<PlayerActionEntity>()?.VisionaryActions.Remove(_vaction);
	}
    public void OnTriggerEnter2D(Collider2D collision)
	{
		var wallmask = LayerMask.GetMask("Wall", "Door", "Bunker", "ThroughDoor");
		if (collision.gameObject.GetComponent<HealthEntity>())
		{
			if (DetonateMode.HasFlag(DetonateModeFlag.DetonateOnTouchEntity)) Detonate();
		}
		else if (wallmask == (wallmask | (1 << collision.gameObject.layer)))
		{
			if (DetonateMode.HasFlag(DetonateModeFlag.DetonateOnTouchWall)) Detonate();
		}
		else if (collision.gameObject.GetComponent<BulletEntity>())
        {
			if (DetonateMode.HasFlag(DetonateModeFlag.DetonateOnTouchProjectile)) Detonate();
		}
	}
	protected override void FixedUpdate()
	{
		if (DetonateMode.HasFlag(DetonateModeFlag.DetonateOnCountdownFinish))
		{
			DetonateTime -= Time.fixedDeltaTime;
			if (DetonateTime <= 0) Detonate();
		}
		base.FixedUpdate();
	}
	public void Detonate()
	{
		if (DetonateFeedback) Instantiate(DetonateFeedback, transform.position, Quaternion.identity);
		GetComponent<PlayMakerFSM>()?.SendEvent("OnDetonate");
		enabled = false;
	}
}
