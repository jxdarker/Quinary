using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using Sirenix.Utilities;

public class PatternDefinition : SerializedScriptableObject
{
    [PreviewField]
    public Sprite Icon;

    public PatternCategory Category;

    [ValueDropdown("GetAllScript")]
    public Dictionary<string, ConfigType> ConfigTypes = new();

    public virtual void OnPatternCreate(Pattern pattern)
    {
        foreach (var name in ConfigTypes.Keys)
        {
            pattern.Configs[name] = ConfigTypes[name] switch
            {
                ConfigType.BooleanConfig => new BooleanConfig(),
                ConfigType.ColorConfig => new ColorConfig(),
                ConfigType.FlowConfig => new FlowConfig(),
                ConfigType.NumberConfig => new NumberConfig(),
                ConfigType.RouteConfig => new RouteConfig(),
                ConfigType.ScaleConfig => new ScaleConfig(),
                ConfigType.TargetConfig => new TargetConfig(),
                ConfigType.VectorConfig => new VectorConfig(),
                ConfigType.ModifyConfig => new ModifyConfig(),
                _ => new FlowConfig()
            };
        }
    }
#if UNITY_EDITOR
    private IEnumerable<Type> GetAllScript()
    {
        return AssemblyUtilities.GetTypes(AssemblyTypeFlags.CustomTypes).Where(x => x.IsClass && !x.IsAbstract && x.InheritsFrom(typeof(PatternConfig)));
    }
#endif
    /*
     * GetData
     */
    public virtual int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(int));
        return default;
    }
    public virtual float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(float));
        return default;
    }
    public virtual bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(bool));
        return default;
    }
    public virtual Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(Vector2));
        return default;
    }
    public virtual Target GetTarget(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(Target));
        return default;
    }
    public virtual Route GetRoute(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        compiler.ThrowNullDataException(pattern, pos, typeof(Route));
        return default;
    }
    public virtual string GetUnlocalizedNameKey() => name;
}
