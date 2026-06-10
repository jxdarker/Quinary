using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using FlowTags;

namespace Patterns
{
    public class Button : Modifier
    {
        public SkillColor color;
        
        public override void BeforeFlowIn(PlayerCellularCompiler compiler, ChipTag board, PatternInfo info)
        {
            var modifiers = Pattern.GetAllModifier(compiler, board, info.Pattern, info.Pos);
            var cooldowns = modifiers.Where(x => x.m.name == "Cooldown");

            if (cooldowns.Count() > 1)
            {
                compiler.ThrowAmbiguousProcessException(cooldowns.Select(x => x.info.Pos));
            }
            else if (cooldowns.Count() == 1)
            {
                var time = cooldowns.First().info.Pattern.GetConfig<NumberConfig>("Cooldown").data;
                compiler.Flags.Add(new CooldownTag(color, time));
                compiler.ExtraPower += time * 10;
            }
        }
    }
}
