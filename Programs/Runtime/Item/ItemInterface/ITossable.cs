using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITossable
{
    public IEnumerator Toss(ItemStack stack, Vector2 destination, GameObject shooter);
    public IEnumerator LinearToss(ItemStack stack, Vector2 center, GameObject shooter, float distance, int amount);
    public IEnumerator CircularToss(ItemStack stack, Vector2 center, GameObject shooter, float totalAngle, int amount);
}
