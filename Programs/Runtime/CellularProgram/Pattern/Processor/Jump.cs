using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

namespace Patterns
{
    public class Jump : Processor
    {
        public virtual Vector2Int NextPosition(PlayerCellularCompiler compiler, ChipTag board, Pattern component, Vector2Int pos)
        {
            var color = component.GetConfig<ColorConfig>("LabelColor").Color;
            var jumptarget = board.Patterns.Find(x => x.Definition.name == "Label" && x.GetConfig<ColorConfig>("LabelColor").Color == color);
            if (jumptarget.Count() > 2)
            {
                compiler.ThrowAmbiguousProcessException(jumptarget.Select(x => x.Pos));
                return default;
            }
            else if (jumptarget.Count() == 0)
            {
                compiler.ThrowProcessTruncatedException(component, pos);
                return default;
            }
            else {
                var result = jumptarget.First();
                return result.Pos.ApplyOn(result.Pattern.GetConfig<ModifyConfig>("ModifyPosition").port);
            }
        }
    }
}