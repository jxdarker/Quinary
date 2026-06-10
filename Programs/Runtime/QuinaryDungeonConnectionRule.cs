using DunGen;
using DunGen.Tags;
using UnityEngine;

public class QuinaryDungeonConnectionRule : MonoBehaviour
{
	public DoorwaySocket SmallSocket;
	public Tag CorridorTileTag;
	public Tag RoomTileTag;

	private TileConnectionRule rule;
	private void OnEnable()
	{
		rule = new TileConnectionRule(CanTilesConnect);
		DoorwayPairFinder.CustomConnectionRules.Add(rule);
	}

	private void OnDisable()
	{
		DoorwayPairFinder.CustomConnectionRules.Remove(rule);
		rule = null;
	}

	private TileConnectionRule.ConnectionResult CanTilesConnect(ProposedConnection connection)
	{
		bool previousTileIsCorridor = connection.PreviousTile.Tags.HasTag(CorridorTileTag);
		bool nextTileIsCorridor = connection.NextTile.Tags.HasTag(CorridorTileTag);

		// 兩走廊可以相連 但不是透過Small Socket而是Big Socket
		return (previousTileIsCorridor, nextTileIsCorridor, connection.PreviousDoorway.Socket == SmallSocket, connection.NextDoorway.Socket == SmallSocket) switch
		{
			(true, true, true, true) => TileConnectionRule.ConnectionResult.Deny,
			_ => TileConnectionRule.ConnectionResult.Passthrough,
		};
	}
}
