using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class HandExtensions
{
    public static Hand OtherHand(this Hand hand)
    {
        return hand switch
        {
            Hand.MainHand => Hand.OffHand,
            _ => Hand.MainHand
        };
    }
}
