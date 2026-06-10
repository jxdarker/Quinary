using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Linq;
public struct SerializedChipData
{
    public SerializedPatternData[,] Patterns;
    public Dictionary<SpecifiedColor, Union> Unions;

    public static SerializedChipData FromChipTag(ChipTag tag)
    {
        var data = new SerializedChipData();
        data.Patterns = new SerializedPatternData[16, 16];
        data.Unions = tag.Unions;

        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                data.Patterns[i, j] = new SerializedPatternData();

                data.Patterns[i, j].Configs = tag.Patterns[i, j]?.Configs;
                data.Patterns[i, j].DefinitionName = tag.Patterns[i, j]?.Definition.name;
            }
        }

        return data;
    }
    public static ChipTag ToChipTag(SerializedChipData data)
    {
        var tag = new ChipTag();
        tag.Patterns = new Pattern[16, 16];
        tag.Unions = data.Unions;

        for (int i = 0; i < 16; i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (data.Patterns[i, j].DefinitionName != null)
                {
                    var def = Addressables.LoadAssetsAsync<PatternDefinition>("Pattern", x => { }).WaitForCompletion().Where(x => data.Patterns[i, j].DefinitionName == x.name).First();
                    tag.Patterns[i, j] = new Pattern(def);
                    tag.Patterns[i, j].Configs = data.Patterns[i, j].Configs;
                }
            }
        }

        return tag;
    }
}