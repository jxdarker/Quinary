using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Parts
{
    public class Sight : SimplePart
    {
        [PreviewField]
        public Sprite Reticle;
        public int Magnificant;
        public VisibleType VisibleObject;
    }
}