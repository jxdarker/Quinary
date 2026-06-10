using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SellingPost
{
    public float Time;
    public ItemStack Stack;
    public int Price;

    public SellingPost(float time, ItemStack stack, int price)
    {
        Time = time;
        Stack = stack;
        Price = price;
    }
}