using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns 
{
    public class SetValue : Processor
    {
        public ParamType TypeSet;

        public override IEnumerator Flowing(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            object value = TypeSet switch
            {
                ParamType.Boolean => pattern.GetConfig<BooleanConfig>("Value").GetBoolean(compiler, board, pattern, pos),
                ParamType.Number => pattern.GetConfig<NumberConfig>("Value").GetNumber(compiler, board, pattern, pos),
                ParamType.Scale => pattern.GetConfig<ScaleConfig>("Value").GetScale(compiler, board, pattern, pos),
                ParamType.Target => pattern.GetConfig<TargetConfig>("Value").GetTarget(compiler, board, pattern, pos),
                ParamType.Vector => pattern.GetConfig<VectorConfig>("Value").GetVector(compiler, board, pattern, pos),
                _ => throw new System.NotImplementedException()
            };

            board.Unions[identifier] = new Union(TypeSet, value);

            yield break;
        }
    }
}


