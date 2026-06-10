using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuinaryRuntimeDungeon : MonoBehaviour
{
	public QuinaryDungeonGenerator Generator = new QuinaryDungeonGenerator();
	public GameObject Root;

	public void Generate()
	{
		if (Root != null)
			Generator.Root = Root;

		if (!Generator.IsGenerating)
			Generator.Generate();
	}
}
