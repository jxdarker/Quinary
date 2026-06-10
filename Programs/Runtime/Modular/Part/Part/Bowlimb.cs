using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Parts
{
    public class Bowlimb : MaterialPart
    {
        public int MaxEnergy;
        public int AimStability;
        public int Weight;

        //未來可能還有弓 因此用dictionary
        public Dictionary<ItemDefinition, Texture2D> BaseOverlays = new();
        public Dictionary<ItemDefinition, Texture2D> BowstringOverlays = new();
    }
}