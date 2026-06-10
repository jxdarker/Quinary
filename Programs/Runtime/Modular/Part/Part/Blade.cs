using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class Blade : SimplePart
    {
        public float SwingSpeed;
        public int Damage;
        public Sector Sector;
        public int Block;
        public float MovementSpeedModifier;
        public Texture2D Base;
        public override bool IsMaterialPart => true;
    }

}
