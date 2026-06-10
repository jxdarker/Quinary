using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class BlockHandler : MonoBehaviour
{
    public GameObject player;
    public ItemStack stack;
    public float BlockDamageAccumulator;
    public void FixedUpdate()
    {
        if (BlockDamageAccumulator > 0)
        {
            BlockDamageAccumulator-= Time.fixedDeltaTime;
        }
    }
    public void StartBlock(ItemStack stack, GameObject actor)
    {
        actor.GetComponent<Animator>().SetBool("Block", true);
        this.stack = stack;
        player = actor;
    }
    public void EndBlock(ItemStack stack, GameObject actor)
    {
        actor.GetComponent<Animator>().SetBool("Block", false);
        this.stack = null;
        player = null;
    }
    public void PoseDamageOnBlockAccumulator(DamageSource source)
    {
        player.GetComponent<Rigidbody2D>().AddForce(-50 * Vector2Extension.DegToVec(transform.rotation.eulerAngles.z));
        BlockDamageAccumulator += source.amount * 0.25f;
        if (stack.definition is IBlockable blockable && BlockDamageAccumulator > blockable.GetMaxBlockDamage(stack))
        {
            Break();
        }
        else
        {
            Instantiate(Addressables.LoadAssetAsync<GameObject>("Block").WaitForCompletion(), transform.position, Quaternion.identity);
        }
    }
    public virtual bool IsBlocking()
    {
        return player != null;
    }
    public virtual bool CanBlockDamage(DamageSource source)
    {
        if (source.Flags.HasFlag(DamageSourceFlags.Inevitable)) return false;
        return stack.definition is IBlockable blockable && blockable.CanBlockDamage(source);
    }
    public virtual void Break()
    {
        var effectable = player.GetComponent<EffectableEntity>();
        if (effectable != null)
        {
            effectable.AddEffect(Effect.GetEffect("Stunned"), 3);
        }
        Instantiate(Addressables.LoadAssetAsync<GameObject>("Break").WaitForCompletion(), transform.position, Quaternion.identity);
    }
    public static BlockHandler Get(GameObject go)
    {
        return go.transform.Find("BlockHandler")?.GetComponent<BlockHandler>();
    }
}
