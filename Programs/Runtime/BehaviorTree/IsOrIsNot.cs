using UnityEngine;

public enum IsOrIsNot
{
    Is,
    IsNot,
}
public static class IsOrIsNotExtensions
{
    public static bool ToBool(this IsOrIsNot Operator)
    {
        return Operator switch
        {
            IsOrIsNot.IsNot => false,
            IsOrIsNot.Is => true,
        };
    }
    public static bool XNOR(this IsOrIsNot Operator, bool Bool)
    {
        return !(Operator.ToBool() ^ Bool);
    }
}