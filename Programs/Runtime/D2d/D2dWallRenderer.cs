using Destructible2D;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class D2dWallRenderer : D2dDestructibleRenderer
{

}


#if UNITY_EDITOR
namespace Destructible2D.Inspector
{
	using UnityEditor;
	using TARGET = D2dWallRenderer;

	[CanEditMultipleObjects]
	[CustomEditor(typeof(TARGET))]
	public class D2dD2dWallRenderer_Editor : D2dDestructible_Editor
	{
		protected override void OnInspector()
		{
			TARGET tgt; TARGET[] tgts; GetTargets(out tgt, out tgts);

			var rebuild = false;

			BeginError(Any(tgts, t => t.OriginalMaterials.Count == 0));
			Draw("originalMaterials", "To rebuild this destructible object its original (non-destructible) material is used.");
			EndError();
			Draw("channels", ref rebuild, "This allows you to set which color channels you want the destructible texture to use.");
			Draw("solidRange", "This allows you to make it so some pixels are harder to destroy than others, based on their alpha value (0 .. 255).\n\n0 = Every pixel is equally easy to destroy.\n\n1 = Values between 0 and 254 receive normal damage, but 255 receives no damage.\n\n10 = Values between 0 and 245 receive normal damage, but 246 receives 90% damage, 247 receives 80%, etc.");
			Draw("rebuildLayer", "When this destructible object is rebuilt, it will be rendered using a temporary camera with everything set to this layer.\n\nNOTE: There must be no visible objects on this layer, otherwise this component will not function properly.");
			Draw("rebuildInGame", "To save scene file size you can Clear your destructible, and allow it to Rebuilt on Start.");
			Draw("pixelsPerUnit", "This allows you to set how many destructible pixels are generated per unit in local space. For example, if your object is 10 units in width + height, and this value is set to 3, then this destructible object will have a resolution of 30x30 pixels.");

			if (Any(tgts, t => t.RebuildInGame == true))
			{
				if (Application.isPlaying == false && Any(tgts, t => t.Ready == true))
				{
					Warning("If you want your destructible sprite to be rebuilt in game, then you should click the Clear button in edit mode.");
				}
				BeginIndent();
				Draw("rebuildOptimizeCount", "This allows you to set how many times the rebuilt alpha data will be optimized when rebuilt on Start.");
				EndIndent();
			}

			if (Any(tgts, t => t.Ready == false && t.RebuildInGame == false))
			{
				Warning("If you want your destructible sprite to be rebuilt on Play, then you should Clear it in edit mode.");
			}

			if (Button("Rebuild") == true)
			{
				Each(tgts, t => t.Rebuild());
			}

			if (Button("Revert Materials") == true)
			{
				Each(tgts, t => t.RevertMaterials());
			}

			Separator();

			base.OnInspector();

			if (rebuild == true)
			{
				Each(tgts, t => t.Rebuild());
			}
		}
	}
}
#endif