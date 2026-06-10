using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AlkaliMetalEntity : BombEntity
{
	public List<TileBase> ExplosionTiles;//鹼金屬和酸、醇、水(飲料)爆炸
    protected override void FixedUpdate()
    {
		var covering = MapManager.Instance.covering;
		if (ExplosionTiles.Contains(covering.GetTile(covering.WorldToCell(transform.position))))
		{
			Detonate();
		}
		base.FixedUpdate();
	}
}
