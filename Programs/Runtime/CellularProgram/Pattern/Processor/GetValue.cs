using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
namespace Patterns
{
    public class GetValue : PatternDefinition
    {
        public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            var value = board.Unions[identifier].GetNumber();
            if (value == null) compiler.ThrowNullDataException(pattern, pos, typeof(int));
            return value ?? default;
        }
        public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            var value = board.Unions[identifier].GetScale();
            if (value == null) compiler.ThrowNullDataException(pattern, pos, typeof(float));
            return value ?? default;
        }
        public override bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            var value = board.Unions[identifier].GetBoolean();
            if (value == null) compiler.ThrowNullDataException(pattern, pos, typeof(bool));
            return value ?? default;
        }
        public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            var value = board.Unions[identifier].GetVector();
            if (value == null) compiler.ThrowNullDataException(pattern, pos, typeof(Vector2));
            return value ?? default;
        }
        public override Target GetTarget(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            var identifier = pattern.GetConfig<ColorConfig>("Value").Color;
            var value = board.Unions[identifier].GetTarget();
            if (value == null) compiler.ThrowNullDataException(pattern, pos, typeof(Target));
            return value ?? default;
        }
    }
}