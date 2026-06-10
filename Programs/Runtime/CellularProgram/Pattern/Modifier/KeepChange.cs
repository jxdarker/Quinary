using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class KeepChange : Modifier
    {
        public override bool IsModifiablePattern(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            return true;
        }
    }
}