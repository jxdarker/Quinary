using System.Collections;
using UnityEngine;

public class RegenerationTrait : Trait, IOnWear
{
    public float RegenDuration;
    public int RegenAmount;
    
    public IEnumerator OnWear(GameObject assaulter)
    {
        var time = 0f;
        while (true)
        {
            if (time >= RegenDuration)
            {
                assaulter.GetComponent<HealthEntity>().UpdateHealth(RegenAmount);
                time = 0f;
            }
            time += Time.fixedDeltaTime;
            yield return null;
        }
    }
}
