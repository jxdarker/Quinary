using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Effects
{
    public class StatusModifyEffect : Effect
    {
        public MoveStatusEnum MoveLimit = MoveStatusEnum.Run;
        public bool DisableUsingItem;
        public bool DisableProcessAction;
        public bool DisableSkill;

        public int StrengthModify;
        public int AgilityModify;
        public int WeightModify;
        public int DexterityModify;
        public int MentalityModify;

        public float FuelConsumeSpeedModify;
        public float PowerConsumeSpeedModify;
        public float PowerGenerateSpeedModify;
        public float HealthGenerateSpeedModify;

        public int MaxHealthModify;
        public int MinHealthModify;
    }
}