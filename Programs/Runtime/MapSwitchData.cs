using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Map
{
    [Serializable]
    public struct MapSwitchData
    {
        public PlayerLevelSwitchMode DestinationPositionType;
        public Vector3 CustomPosition;
        public int PrevLevel;
        public int NextLevel;

        public MapSwitchData(PlayerLevelSwitchMode destinationPosition, int prevLevel, int nextLevel, Vector3 customPosition = new())
        {
            DestinationPositionType = destinationPosition;
            CustomPosition = customPosition;
            PrevLevel = prevLevel;
            NextLevel = nextLevel;
        }
    }
    public enum PlayerLevelSwitchMode
    {
        CustomPosition,
        Upstair,
        Downstair
    }
}