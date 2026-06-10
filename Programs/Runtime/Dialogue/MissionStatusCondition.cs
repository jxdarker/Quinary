using UnityEngine;
using System.Linq;

namespace ZetanStudio.Examples
{
    using ConditionSystem;

    public class MissionStatusCondition : Condition
    {
        public Mission Mission;
        public MissionStatus MissionStatus;
        public override bool IsValid => true;

        public override bool IsMet()
        {
            switch (MissionStatus)
            {
                case MissionStatus.InProgress:
                    return GameManager.Instance.Player.GetComponent<PlayerStatus>().Missions.Exists(x => x.Mission == Mission && x.MissionStatus == MissionStatus.InProgress);
                case MissionStatus.Completed:
                    return GameManager.Instance.Player.GetComponent<PlayerStatus>().Missions.Exists(x => x.Mission == Mission && x.MissionStatus == MissionStatus.Completed);
                case MissionStatus.NotStarted:
                    return !GameManager.Instance.Player.GetComponent<PlayerStatus>().Missions.Exists(x => x.Mission == Mission);
                default:
                    return false;
            }
        }
    }
}