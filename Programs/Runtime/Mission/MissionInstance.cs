using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MissionInstance
{
    public Mission Mission;
    public MissionStatus MissionStatus;
}
public enum MissionStatus
{
    NotStarted,
    InProgress,
    ObjectivesCompleted, //用於怪物已被殺死但是還沒去找npc 因為npc可能在不同樓層 ondead呼叫不到他
    Completed,
    Failed
}