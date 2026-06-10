using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasMode
{
    public int ModeCount();
    public Sprite GetModeIcon(int index);

}
