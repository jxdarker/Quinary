using Parts;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepairChamber : MonoBehaviour
{
    public List<Effect> RemovableEffects;
    public float RepairingTimeLeft;
    public GameObject Feedback;
    public Sprite EnoughPower;
    public Sprite NotEnoughPower;
    public GameObject FeedbackInstance;
    public bool CanRepair(PlayerStatus ps)
    {
        var input = GetComponent<StorageFacility>().storage[0].Items[0, 0];
        if (ps.Power < (int)(ps.MaximumPower * 0.5f)) return false;
        var health = ps.Health;

        var mi = input?.definition?.ItemLabels?.GetMaterialLabel();
        if (mi != null && input.definition.name == "NaniteSpray")
        {
            return health switch
            {
                >= 80 => input.amount >= 3,
                >= 50 => input.amount >= 2,
                _ => input.amount >= 1
            };
        }
        return false;
    }
    public int RepairTime(PlayerStatus ps)
    {
        var health = ps.Health;
        if (health >= 80)
        {
            return 20;
        }
        else if (health >= 50)
        {
            return 25;
        }
        else
        {
            return 30;
        }
    }
    public void OnRepairStart(PlayerStatus ps)
    {
        if (ps.Health < 80)
        {
            GetComponent<StorageFacility>().storage[0].ConsumeItem((0, 0), 1);
        }
        ps.Power = ps.Power - (int)(ps.MaximumPower * 0.5f);
        FeedbackInstance = Instantiate(Feedback, ps.transform.position, Quaternion.identity);
    }
    public void OnRepairDone(PlayerStatus ps)
    {
        ps.Health = ps.MaximumHealth;

        var effectable = ps.GetComponent<EffectableEntity>();
        foreach (var eff in RemovableEffects)
        {
            if(effectable.HasEffect(eff)) effectable.RemoveEffect(eff);
        }
        Destroy(FeedbackInstance);
    }
    //TODO
    public Sprite GetIngredientImage(PlayerStatus ps)
    {
        if (ps.Power < (int)(ps.MaximumPower * 0.5f))
        {
            return NotEnoughPower;
        }
        else
        {
            return EnoughPower;
        }
    }
    public Sprite GetPowerImage(PlayerStatus ps)
    {
        if (ps.Power < (int)(ps.MaximumPower * 0.5f))
        {
            return NotEnoughPower;
        }
        else
        {
            return EnoughPower;
        }
    }
}