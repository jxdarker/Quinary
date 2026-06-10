using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
namespace Patterns
{
    public class Select : Processor
    {
        public virtual Vector2Int NextPosition(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            if (component.GetConfig<BooleanConfig>("If").GetBoolean(compiler, board, component, pos))
            {
                return component.GetConfig<FlowConfig>("Then").port.ToVector() + pos;
            }
            else
            {
                return component.GetConfig<FlowConfig>("Else").port.ToVector() + pos;
            }
        }
    }
}