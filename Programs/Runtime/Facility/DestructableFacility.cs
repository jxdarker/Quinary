using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Destructible2D;
using System.Linq;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine.AddressableAssets;

public class DestructableFacility : SerializedMonoBehaviour, IFlammable
{
    public D2dDestructibleSprite destructibleSprite => GetComponent<D2dDestructibleSprite>();
    public bool Flammable;
    private GameObject BurningFeedbackInstance;
    public DropLootTable LootTable;
    public GameObject DestructedFeedback;
    private float _counter;
    public float DestructedRatio = 0.5f;

    Vector2 Size;
    public Texture2D AlphaShape;
    void FixedUpdate()
    {
        if(BurningFeedbackInstance)
        {
            var shape = BurningFeedbackInstance.GetComponent<ParticleSystem>().shape;
            shape.mesh = GetComponent<CompositeCollider2D>().CreateMesh(true, true);

            if (_counter > 0.5f)
            {
                var collidertransform = transform.Find("Collider");
                var colliders = collidertransform.GetComponents<PolygonCollider2D>();
                var randnumber1 = Random.Range(0, colliders.Length);
                var randcollider = colliders[randnumber1];
                var randnumber2 = Random.Range(0, randcollider.GetTotalPointCount());
                var randpos = collidertransform.TransformPoint(randcollider.points[randnumber2]); 
                D2dQuinaryUtilities.Paint(GetComponent<D2dDestructible>(), D2dDestructible.PaintType.Cut, randpos, Size, null, AlphaShape);
                _counter = 0;
            }
            _counter += Time.fixedDeltaTime;
        }

        if (destructibleSprite.AlphaRatio < DestructedRatio)
        {
            OnDestructed();
        }
    }
    void OnDestroy()
    {
        Destroy(BurningFeedbackInstance);
    }
    public void OnDestructed()
    {
        List<ItemStack> DropItems = new();
        var storagef = GetComponent<StorageFacility>();


        //原儲存物
        if (storagef)
        {
            foreach (var storage in storagef.storage)
            {
                foreach (var item in storage.Items.Cast<ItemStack>())
                {
                    if(item != null) DropItems.Add(item);
                }
            }
        }

        //戰利品

        var loots = LootTable?.SpawnLoot();
        var list = loots != null ? DropItems.Concat(loots) : DropItems;

        //生成
        foreach (var stack in list)
        {
            var go = ItemFacility.CreateGameObjectWithForce(stack, transform.position + MMMaths.RandomVector3(new(-1, -1, -1),new(1, 1, 1)));
        }

        if (DestructedFeedback != null) Instantiate(DestructedFeedback, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    public void Ignite()
    {
        if (Flammable && !BurningFeedbackInstance)
        {
            BurningFeedbackInstance = Instantiate(Addressables.LoadAssetAsync<GameObject>("FacilityFire").WaitForCompletion(), new Vector3(0, 0, 0), Quaternion.identity);
            _counter = 0;
        }
    }

    public void PutOut()
    {
        if (Flammable && BurningFeedbackInstance)
        {

        }
    }
}
