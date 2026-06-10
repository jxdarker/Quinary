using System;
using System.Collections;
using UnityEngine;

public class ArcFurnace : MonoBehaviour
{
    public SmeltingRecipe Recipe;
    public Coroutine SmeltingCoroutine;
    public event Action OnSmeltingDone;
    public event Action<float> OnSmeltingTick;
    public float SmeltingTime(ItemStack Catalyst)
    {
        var speed = Catalyst?.definition?.name switch
        {
            "Borax" => 2f,
            "Fluorite" => 1.5f,
            _ => 1f
        };
        return Recipe.RecipeTime / speed;
    }
    public bool CanEditInputOutput()
    {
        return SmeltingCoroutine == null;
    }
    public void SetSmelt(SmeltingRecipe Recipe)
    {
        this.Recipe = Recipe;
        SmeltingCoroutine = StartCoroutine(SmeltCoroutine());
    }
    void OnDone()
    {
        SmeltingCoroutine = null;
        Recipe.Craft(GetComponent<StorageFacility>(), null, false);
    }
    public IEnumerator SmeltCoroutine()
    {
        float RepairingTime = SmeltingTime(GetComponent<StorageFacility>().storage[2][0, 0]);
        float RepairingTimeLeft = RepairingTime;
        while (RepairingTimeLeft > 0)
        {
            RepairingTimeLeft -= Time.fixedDeltaTime;
            OnSmeltingTick?.Invoke(RepairingTimeLeft / RepairingTime);
            yield return null;
        }
        OnSmeltingDone?.Invoke();
        OnDone();
    }
}
