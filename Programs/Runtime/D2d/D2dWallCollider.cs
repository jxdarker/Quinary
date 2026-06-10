using UnityEngine;
using System.Collections;
using CW.Common;
using FunkyCode;

namespace Destructible2D
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[RequireComponent(typeof(D2dDestructible))]
	public class D2dWallCollider : D2dPolygonCollider
    {
		protected override void Awake()
		{

		}
		public override PolygonCollider2D AddCollider()
		{
			PolygonCollider2D pcollider;
            if (colliderPool.Count > 0)
            {
				pcollider = colliderPool.Pop();
			}
            else
            {
				var ngo = new GameObject("Collider");
				ngo.layer = LayerMask.NameToLayer("Wall");
				ngo.transform.parent = child.transform;
				ngo.transform.localPosition = Vector3.zero;
				ngo.transform.localScale = new Vector3(1, 1, 1);

				pcollider = ngo.AddComponent<PolygonCollider2D>();

				var lcollider = ngo.AddComponent<LightCollider2D>();
				lcollider.shadowType = LightCollider2D.ShadowType.Collider2D;
				lcollider.shadowLayer = 2;

				lcollider.maskType = LightCollider2D.MaskType.Collider2D;
				lcollider.maskLayer = 2;
			}

			Refresh(pcollider);

			return pcollider;
		}
		public Cell GetCell(int cellX, int cellY)
		{
			return null;
		}
		public (int cellX, int cellY) FindCellIndex(Vector2 point)
		{
			return (0, 0);
		}
	}
}
#if UNITY_EDITOR
namespace Destructible2D.Inspector
{
	using UnityEditor;
	using TARGET = D2dWallCollider;

	[CanEditMultipleObjects]
	[CustomEditor(typeof(TARGET))]
	public class D2dKeepCollidersPolygonCollider_Editor : D2dCollider_Editor
	{
		protected override void OnInspector()
		{
			TARGET tgt; TARGET[] tgts; GetTargets(out tgt, out tgts);

			base.OnInspector();

			var rebuild = false;

			Draw("cellSize", ref rebuild, "This allows you to change the pixel width & height of each collider cell to improve performance. The pixel size you choose should be in relation to the typical size of destruction in your scene.");
			Draw("straighten", ref rebuild, "This allows you to control how easily the edges can merge together. A higher value gives better performance, but less accurate colliders.");

			Separator();

			if (Button("Rebuild") == true)
			{
				Each(tgts, t => t.Rebuild(), true);
			}

			if (rebuild == true) Each(tgts, t => t.Rebuild(), true);
		}
	}
}
#endif