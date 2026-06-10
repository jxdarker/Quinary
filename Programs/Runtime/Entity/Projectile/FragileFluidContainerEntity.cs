using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FragileFluidContainerEntity : TossedEntity
{
    public FluidDefinition fluid;
    public int Amount;
    public GameObject ShatteredFeedback;
    public override void Landing()
    {
        GetComponent<Rigidbody2D>().linearDamping = 10; 
        var map = MapManager.Instance;
        var pos = map.covering.WorldToCell(transform.position);
        map.PourLiquid(fluid.Tile, (Vector2Int)pos, Amount * 10);
        var colliders = Physics2D.OverlapCircleAll(transform.position, 5f);
        foreach (var collider in colliders)
        {
            fluid.OnPoured(collider.gameObject);
        }
        Instantiate(ShatteredFeedback, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Landing();
        }
    }
}
