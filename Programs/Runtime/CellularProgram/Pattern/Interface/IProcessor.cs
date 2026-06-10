using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IProcessor
{
    public IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos);

    public virtual Vector2Int NextPosition(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
    {
        return pos.ApplyOn(component.Configs.Get<FlowConfig>("NextPosition").port);
    }
}
