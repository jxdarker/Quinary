using System.Collections.Generic;
using UnityEngine;

namespace ItemLabels
{
    public class MaterialLabel : ItemLabel
    {
        public MaterialType type;

        public int Hardness;
        public int Toughness;
        public int Density;

        public int Stability;
        public int Mesatude;

        public List<Trait> Traits = new();

        public Color Color = Color.white;
        public IEnumerable<ItemStats> GetStatsDisplay(ItemStack stack)
        {
            yield return new("Hardness", Hardness);
            yield return new("Toughness", Toughness);
            yield return new("Density", Density);
            yield return new("Stability", Stability);
            yield return new("Mesatude", Mesatude);
            yield return new("Traits", Traits);
        }
    }
}