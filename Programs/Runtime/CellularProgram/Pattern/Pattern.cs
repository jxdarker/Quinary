using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using System;
using System.Linq;
using Sirenix.Serialization;
using Patterns;

[Serializable]
public class Pattern
{
    public PatternDefinition Definition;
    public Dictionary<string, PatternConfig> Configs = new();
    
    public Pattern(PatternDefinition Definition)
    {
        this.Definition = Definition;
        Definition.OnPatternCreate(this);
    }
    public T GetConfig<T>(string Name) where T : PatternConfig
    {
        return Configs.Get<T>(Name);
    }
    public static IEnumerable<(Modifier m,PatternInfo info)> GetAllModifier(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        var modifiers = board.Patterns.FindType<Modifier>();
        return from modifier in modifiers let x = modifier.Pattern.Definition as Modifier where x.ModifyPosition(compiler, board, modifier.Pattern, modifier.Pos) == pos select (x, modifier);
    }
    public static IEnumerable<(Modifier m, PatternInfo info)> Get01Modifier(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos, string target)
    {
        var modifiers = board.Patterns.FindType<Modifier>();
        var targetmodifiers = from modifier in modifiers let x = modifier.Pattern.Definition as Modifier where x.ModifyPosition(compiler, board, modifier.Pattern, modifier.Pos) == pos && modifier.Pattern.Definition.name == target select(x, modifier);
        if (targetmodifiers.Count() >= 2)
        {
            compiler.ThrowAmbiguousProcessException(targetmodifiers.Select(a => a.modifier.Pos));
        }
        return targetmodifiers;
    }

    public static Vector2Int ToBoardPosition(Vector2 localPosition)
    {
        var x = Math.Floor((localPosition.x - 1) / 18) + 8;
        var y = Math.Floor((localPosition.y - 1) / 18) + 8;
        return new Vector2Int((int)x, (int)y);
    }
    public static Vector2 ToLocalPosition(Vector2Int boardPosition)
    {
        var x = (boardPosition.x - 8) * 18 + 1;
        var y = (boardPosition.y - 8) * 18 + 1;
        return new Vector2(x, y);
    }
}
