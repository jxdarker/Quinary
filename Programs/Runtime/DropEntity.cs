using MoreMountains.Tools;
using UnityEngine;
/*
 *  第一個boss 掉落隨機更好的robofunctor interface
 *  第二個boss 
 *  第三個boss
 */
public class DropEntity : MonoBehaviour
{
    public DropLootTable LootTable;
    void Start()
    {
        if (LootTable) GetComponent<HealthEntity>().OnDead += Drop;
    }
    void Drop()
    {
        //生成
        foreach (var stack in LootTable.SpawnLoot())
        {
            var go = ItemFacility.CreateGameObjectWithForce(stack, transform.position + MMMaths.RandomVector3(new(-1, -1, -1), new(1, 1, 1)));
        }

    }
}
