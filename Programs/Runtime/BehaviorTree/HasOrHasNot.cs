using UnityEngine;

public enum HasOrHasNot
{
    Has,
    HasNot,
}
public static class HasOrHasNotExtensions
{
    public static bool ToBool(this HasOrHasNot Operator)
    {
        return Operator switch
        {
            HasOrHasNot.HasNot => false,
            HasOrHasNot.Has => true,
        };
    }
    public static bool XNOR(this HasOrHasNot Operator, bool Bool)
    {
        return !(Operator.ToBool() ^ Bool);
    }
}