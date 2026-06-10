using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class ShieldPlate : SimplePart
    {
        public float Block;
        public float DizzyTime;
        public float VisionBlock;
        public float SpeedModifier;
        public bool DropOnBreak;
        public Texture2D Base;
        public override bool IsMaterialPart => true;
    }
}

