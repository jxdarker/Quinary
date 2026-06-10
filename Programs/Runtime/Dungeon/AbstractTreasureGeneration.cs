using DunGen;
using UnityEngine;

public abstract class AbstractTreasureGeneration : MonoBehaviour
{
	public abstract void Process(RandomStream randomStream);
}
