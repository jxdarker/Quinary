using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeTimeEntity : SerializedMonoBehaviour
{

	public float LifeTime = 5f;

	private void Start()
    {
		if(LifeTime > 0) Destroy(gameObject, LifeTime);
	}

}
