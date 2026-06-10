using CW.Common;
using Destructible2D;
using UnityEngine;

public class D2dKeepCompositePolygonCollider : D2dPolygonCollider
{
	protected override void Awake()
	{
		var c2d = GetComponent<Collider2D>();
		if (c2d && c2d is not CompositeCollider2D)
		{
			var collider2Ds = GetComponents<Collider2D>();

			for (var i = collider2Ds.Length - 1; i >= 0; i--)
			{
				CwHelper.Destroy(collider2Ds[i]);
			}
		}
	}
}
