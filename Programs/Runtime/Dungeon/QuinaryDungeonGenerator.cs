using Destructible2D;
using DunGen;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class QuinaryDungeonGenerator : DungeonGenerator
{

	protected override IEnumerator PostProcess()
	{
		GenerationStats.BeginTime(GenerationStatus.PostProcessing);
		ChangeStatus(GenerationStatus.PostProcessing);
		int length = proxyDungeon.MainPathTiles.Count;

		//
		// Need to sort list manually to avoid compilation problems on iOS
		int maxBranchDepth = 0;

		if (proxyDungeon.BranchPathTiles.Count > 0)
		{
			var branchTiles = proxyDungeon.BranchPathTiles.ToList();
			branchTiles.Sort((a, b) =>
			{
				return b.Placement.BranchDepth.CompareTo(a.Placement.BranchDepth);
			});

			maxBranchDepth = branchTiles[0].Placement.BranchDepth;
		}
		// End calculate max branch depth
		//

		// Waiting one frame so objects are in their expected state
		yield return null;


		// Order post-process steps by priority
		postProcessSteps.Sort((a, b) =>
		{
			return b.Priority.CompareTo(a.Priority);
		});

		// Apply any post-process to be run BEFORE built-in post-processing is run
		foreach (var step in postProcessSteps)
		{
			if (ShouldSkipFrame(false))
				yield return null;

			if (step.Phase == PostProcessPhase.BeforeBuiltIn)
				step.PostProcessCallback(this);
		}


		// Waiting one frame so objects are in their expected state
		yield return null;

		foreach (var tile in CurrentDungeon.AllTiles)
		{
			if (ShouldSkipFrame(false))
				yield return null;

			tile.Placement.NormalizedPathDepth = tile.Placement.PathDepth / (float)(length - 1);
		}

		CurrentDungeon.PostGenerateDungeon(this);

		MapManager.Instance.wall.GetComponent<D2dDestructibleRenderer>().Rebuild();

		ProcessLocalProps();
		//ProcessGlobalProps();

		GenerateTreasure();
		PlaceLocksAndKeys();

		RemoveGenerationGameObject();

		GenerationStats.SetRoomStatistics(CurrentDungeon.MainPathTiles.Count, CurrentDungeon.BranchPathTiles.Count, maxBranchDepth);
		preProcessData.Clear();


		// Waiting one frame so objects are in their expected state
		yield return null;


		// Apply any post-process to be run AFTER built-in post-processing is run
		foreach (var step in postProcessSteps)
		{
			if (ShouldSkipFrame(false))
				yield return null;

			if (step.Phase == PostProcessPhase.AfterBuiltIn)
				step.PostProcessCallback(this);
		}


		// Finalise
		GenerationStats.EndTime();

		// Activate all door gameobjects that were added to doorways
		foreach (var door in CurrentDungeon.Doors)
			if (door != null)
				door.SetActive(true);
	}

	public void RemoveGenerationGameObject()
    {
		var props = Root.GetComponentsInChildren<RandomProp>();

		foreach (var prop in props)
		{
			GameObject.Destroy(prop.gameObject);
		}

		var allObj = CurrentDungeon.AllTiles.SelectMany(x => x.AllDoorways).SelectMany(x => x.ConnectorSceneObjects).Concat(CurrentDungeon.AllTiles.SelectMany(x => x.AllDoorways).SelectMany(x => x.BlockerSceneObjects));
		foreach (var obj in allObj)
		{
            if (obj && !obj.activeSelf)
            {
				GameObject.Destroy(obj);
            }
		}
	}

	public void GenerateTreasure()
	{
		var props = Root.GetComponentsInChildren<AbstractTreasureGeneration>();

		foreach (var prop in props)
		{
			if (MapManager.Instance.CurrentInfo.GenerateTreasure) prop.Process(RandomStream);
			GameObject.Destroy(prop);

		}
	}
	public new void PlaceLocksAndKeys()
	{
		var LockableRooms = Root.GetComponentsInChildren<LockableRoom>();
		var KeySpawnableRooms = Root.GetComponentsInChildren<KeySpawnableRoom>();

		var lockamount = RandomStream.Next(0, Mathf.Min(KeySpawnableRooms.Count(), LockableRooms.Count(), 4));
		Debug.Log(lockamount);

		var lockables = RandomUtilities.GetRandomCombination(LockableRooms, lockamount, RandomStream);
		var keyspawnables = RandomUtilities.GetRandomCombination(KeySpawnableRooms, lockamount, RandomStream);

		for (int i = 0; i < lockamount; i++)
		{
			int password = RandomStream.Next(-100000000, 100000000);
			lockables[i].OnDistributeLock(password);
			keyspawnables[i].OnDistributeKey(password, RandomStream);
		}
	}
}
