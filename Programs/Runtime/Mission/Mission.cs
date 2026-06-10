using UnityEngine;

public class Mission : ScriptableObject
{
    public static bool operator ==(Mission a, Mission b)
    {
        return a?.name == b?.name;
    }
    public static bool operator !=(Mission a, Mission b)
    {
        return !(a == b);
    }
}
