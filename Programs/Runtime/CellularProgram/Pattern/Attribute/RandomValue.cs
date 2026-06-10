using UnityEngine;

public class RandomValue : PatternDefinition
{
    public override int GetNumber(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        return Random.Range(-9999, 10000);
    }
    public override float GetScale(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        return Random.Range(-10000, 10000);
    }
    public override bool GetBoolean(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        return Random.Range(0, 2) == 0;
    }
    public override Vector2 GetVector(PlayerCellularCompiler compiler, ChipTag board, Pattern pattern, Vector2Int pos)
    {
        return new Vector2(Random.Range(-10000, 10000), Random.Range(-10000, 10000));
    }
}
