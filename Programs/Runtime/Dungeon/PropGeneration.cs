using DunGen;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public abstract class PropGeneration<T> : RandomProp where T : IHasWeight
{
    [MinMaxSlider(0, 10)]
    public Vector2Int Amount;

    private List<Collider2D> _results = new();
    protected abstract List<T> Props { get; }
    public override void Process(RandomStream randomStream, DunGen.Tile tile, ref List<GameObject> spawnedObjects)
    { 
        if (Props.Count <= 0) return;

        var gftm = GetComponent<Tilemap>();
        var max = IHasWeight.CalculateTotalWeight(Props);
        var amount = randomStream.Next(Amount.x, Amount.y + 1); //因為不包含max

        for (int i = 0; i < amount; i++)
        {
            Generate(randomStream, gftm, max, tile);
        }
    }
    protected abstract void Generate(RandomStream randomStream, Tilemap gftm, int max, DunGen.Tile tile);
    protected bool IsValidCollision(GameObject newProp, ContactFilter2D filter)
    {
        return !MoveEntity.CheckCollision(newProp, filter, _results);
    }
}
