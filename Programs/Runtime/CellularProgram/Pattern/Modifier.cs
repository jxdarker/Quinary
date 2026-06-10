using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Patterns
{
    public class Modifier : PatternDefinition
    {
        //這裡的pattern pos 是要填入當前的Modifier
        public virtual Vector2Int ModifyPosition(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
        {
            return pos.ApplyOn(pattern.Configs.Get<ModifyConfig>("ModifyPosition").port.ToVector());
        }
        public virtual bool IsModifiablePattern(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            return true;
        }

        //以下的pattern pos 是要填入當前的Current Pattern
        /*
         * Flow 
         */
        public virtual void BeforeFlowIn(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {

        }
        public virtual void AfterFlowOut(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {

        }
        /*
         * Data
         */
        public virtual void OnGetData(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {

        }
        /*
         * Modify
         */
        public virtual void OnModify(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {

        }
    }
}