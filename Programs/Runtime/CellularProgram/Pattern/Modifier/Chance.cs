using UnityEngine;

namespace Patterns
{
    public class Chance : Modifier
    {
        public override bool IsModifiablePattern(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            return true;
        }
    }
}