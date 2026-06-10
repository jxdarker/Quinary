using ItemLabels;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItemTags
{
    public class PartTag : ItemTag
    {
        public PartDefinition definition;
        public List<Modification> modifications;
        public ItemDefinition materialDefinition;
        public MaterialLabel material => materialDefinition?.ItemLabels?.GetMaterialLabel();
        public PartTag()
        {
            modifications = new();
        }
        public PartTag(PartDefinition definition, ItemDefinition material = null, List<Modification> modifications = null)
        {
            this.definition = definition;
            this.modifications = modifications ?? new();
            this.materialDefinition = material;
        }
        public (int stability, int mesatude) GetSinglePartCost()
        {
            int Stability = 0;
            int Mesatude = 0;

            Stability -= definition.StabilityCost;
            Mesatude -= definition.MesatudeCost;

            if (modifications != null)
            {
                foreach (var mod in modifications)
                {
                    Stability -= mod.StabilityCost;
                    Mesatude -= mod.MesatudeCost;
                }
            }

            return (Stability, Mesatude);
        }
    }
}