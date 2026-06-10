using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

[ExecuteInEditMode]
public class ItemFacility : SerializedMonoBehaviour, IKeySpawnable
{
    public ItemStack itemStack;
    public GameObject Feedback;
    void Start()
    {
        UpdatePreference();
    }
    void OnValidate()
    {
        if (gameObject.active && transform.GetComponentInChildren<SpriteRenderer>() != null && itemStack != null) UpdatePreference();
    }
    public void UpdatePreference()
    {
        var mat = itemStack.GetMaterial();
        if (mat)
        {
            transform.GetComponentInChildren<SpriteRenderer>().sprite = Addressables.LoadAssetAsync<Sprite>("Item/missing").WaitForCompletion();
            transform.GetComponentInChildren<SpriteRenderer>().material = mat;
        }
        else
        {
            transform.GetComponentInChildren<SpriteRenderer>().sprite = itemStack.GetIcon();
            transform.GetComponentInChildren<SpriteRenderer>().material = Addressables.LoadAssetAsync<Material>("ItemDefaultMaterial").WaitForCompletion();
        }
    }
    public virtual void TryPick(PlayerInventory inventory)
    {
        if (inventory.AddItem(itemStack))
        {
            Instantiate(Feedback, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    public static GameObject CreateGameObject(ItemStack stack, Vector3 pos, Transform parent = null)
    {
        var itementity = Addressables.LoadAssetAsync<GameObject>("Facility/ItemFacility").WaitForCompletion();
        var newitementity = Instantiate(itementity, pos, Quaternion.identity, parent);
        newitementity.GetComponent<ItemFacility>().itemStack = stack;
        return newitementity;
    }
    public static GameObject CreateGameObjectWithForce(ItemStack stack, Vector3 position, Vector2 direction, Transform parent = null)
    {
        var ie = CreateGameObject(stack, position, parent);
        ie.GetComponent<Rigidbody2D>().AddForce(direction * 200f);
        return ie;
    }
    public static GameObject CreateGameObjectWithForce(ItemStack stack, Vector3 position, Transform parent = null)
    {
        var ie = CreateGameObject(stack, position, parent);
        ie.GetComponent<Rigidbody2D>().AddForce(Random.insideUnitCircle * 200f);
        return ie;
    }
    public void OnDistributeKey(int password)
    {
        itemStack = new ItemStack(ItemDefinition.Get("KeyCard"), 1);
        itemStack.tags.Add(new KeyTag(password));
        UpdatePreference();
    }
    public static ItemFacility GetItemFacility(GameObject player)
    {
        var filter = new ContactFilter2D();
        List<Collider2D> a = new();
        filter.useTriggers = true;
        Physics2D.OverlapCircle(player.transform.position, 1.5f, filter, a);
        var notordered = a.Where(x => x.GetComponent<ItemFacility>());
        if (notordered.Count() != 0)
        {
            var ordered = notordered.Select(x => x.GetComponent<ItemFacility>()).OrderBy(x => (x.transform.position - player.transform.position).magnitude);
            return ordered.First();
        }
        else return null;
    }
}