using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FlowTags
{
    public class CooldownTag : FlowTag
    {
        public SkillColor Color;
        public int Cooldown;

        public CooldownTag(SkillColor color, int cooldown)
        {
            Color = color;
            Cooldown = cooldown;
        }
    }
}
