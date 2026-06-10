using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Parts;

public class Blink : Behavior
{
    public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        var soul = compiler.GetComponent<PlayerInventory>().Core.tags.GetPartTag<Soul>();
        if (soul?.modifications?.Find(x => x.name == "ProbabilityManipulation") ?? false)
        {
            yield return new WaitForSeconds(0.5f);
            var vector = component.GetConfig<VectorConfig>("Position").GetVector(compiler, board, component, pos);

            if (!compiler.UpdatePower(-10 * Mathf.CeilToInt(vector.magnitude))) yield break;

            compiler.transform.position += vector.ZeroZ();
            yield return new WaitForSeconds(0.5f);
        }
        else
        {
            yield break;
        }
    }
}
