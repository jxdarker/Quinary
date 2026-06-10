using DunGen;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Linq;

public static class RandomUtilities
{
    public static List<T> GetRandomCombination<T>(IList<T> list, int amount)
    {
        List<int> numbers = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            numbers.Add(i);
        }

        List<T> randomElements = new List<T>();
        for (int i = 0; i < amount; i++)
        {
            int index = Random.Range(0, numbers.Count);
            randomElements.Add(list[numbers[index]]);
            numbers.RemoveAt(index);
        }
        return randomElements;
    }
    public static List<T> GetRandomCombination<T>(IList<T> list, int amount, RandomStream rs)
    {
        List<int> numbers = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            numbers.Add(i);
        }

        List<T> randomElements = new List<T>();
        for (int i = 0; i < amount; i++)
        {
            int index = rs.Next(0, numbers.Count);
            randomElements.Add(list[numbers[index]]);
            numbers.RemoveAt(index);
        }
        return randomElements;
    }
    public static T GetRandom<T>(IList<T> list)
    {
        int index = Random.Range(0, list.Count);
        return list[index];
    }
    public static T GetRandom<T>(IList<T> list, out int index, int[] excludeIndices = null)
    {
        if (excludeIndices != null && excludeIndices.Length >= list.Count)
        {
            throw new ArgumentException("No valid indices available to select from");
        }

        do
        {
            index = Random.Range(0, list.Count);
        }
        while (excludeIndices != null && excludeIndices.Contains(index));

        return list[index];
    }
    public static T GetRandom<T>(IList<T> list, RandomStream rs)
    {
        int index = rs.Next(0, list.Count);
        return list[index];
    }
    public static int TotalWeight<T>(this IList<T> list) where T : IWeighted => list.Sum(x => x.Weight);
    public static int IndexOfNearestWeight<T>(this IList<T> list, int targetWeight) where T : IWeighted
    {
        int AccumulateWeight = 0;
        int index = 0;
        foreach (var entry in list)
        {
            AccumulateWeight += entry.Weight;
            if (AccumulateWeight > targetWeight) break;
            index++;
        }
        return index;
    }
    public static T GetRandomSingle<T>(this IList<T> list) where T : IWeighted
    {
        int Total = list.TotalWeight();
        int RandomWeight = Random.Range(1, Total);
        var index = list.IndexOfNearestWeight(RandomWeight);
        return list[index];
    }
}
