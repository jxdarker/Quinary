using Effects;
using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class PlayerStatus
{
    public int Strength; //力量越高 進戰傷害越快 格擋能力越強 射擊穩定越高
    public int Agility; //敏捷越高 移速越快 煞車速度越快
    public int Dexterity; //靈巧越高 使用速度越快 合成速度越快
    public int Weight; //重量越高 抗擊退越高 移速越慢 後座力越低
    public int Mentality; //理智越高 異常狀態抵禦能力越高 魔法越強
    public void RecalculateDefenseStats()
    {
        /*
         * Equipment影響
         */

        var inv = GetComponent<PlayerInventory>();
        var body = inv.Body?.definition as Body;
        foreach (DamageType t in Enum.GetValues(typeof(DamageType)))
        {
            defenseStats.Defense[t] = body?.GetDefenseValue(inv.Body, t) ?? 0;
        }
        if (body)
        {
            foreach (DamageType t in Enum.GetValues(typeof(DamageType)))
            {
                var r = body.GetTransformValue(inv.Body, t);
                if (r.max != 0) defenseStats.Transform[t] = r;
            }
        }
        else
        {
            defenseStats.Transform.Clear();
        }
        /*
         * Effect影響
         */
    }
    public void RecalculateStats()
    {
        Strength = 0;
        Agility = 0;
        Dexterity = 0;
        Weight = 0;
        Mentality = 0;

        /*
         * Equipment影響
         */

        var inv = GetComponent<PlayerInventory>();
        var armsmuscle = inv.Arms?.GetPartDefinition<ArtificialMuscle>();
        var legsmuscle = inv.Legs?.GetPartDefinition<ArtificialMuscle>();
        Strength += armsmuscle?.Strength ?? 0;
        Dexterity += armsmuscle?.Dexterity ?? 0;
        Agility += legsmuscle?.Agility ?? 0;

        /*
         * Effect影響
         */
        var effects = GetComponent<EffectableEntity>().EffectList;
        foreach (var effect in effects)
        {
            if (effect.effect is StatusModifyEffect sme)
            {
                Strength += sme.StrengthModify;
                Agility += sme.AgilityModify;
                Dexterity += sme.DexterityModify;
                Weight += sme.WeightModify;
                Mentality += sme.MentalityModify;
            }
        }

        /*
         * Modifier
         */

        foreach (var modifier in StatsModifiers)
        {
            Strength += modifier.modifier.flatStrength;
            Agility += modifier.modifier.flatAgility;
            Dexterity += modifier.modifier.flatDexterity;
            Weight += modifier.modifier.flatWeight;
            Mentality += modifier.modifier.flatMentality;
        }
    }
}
