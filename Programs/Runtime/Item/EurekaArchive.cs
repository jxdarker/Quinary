using Parts;
using UnityEngine;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class EurekaArchive : ProgressItem
{
    public List<Modification> ModificationsList = new();
    public override void OnProgressEnd(Hand hand, ItemStack stack, GameObject player)
    {
        player.GetComponent<PlayerInventory>().Core.tags.GetPartTag<Soul>().modifications.Add(ModificationsList[Random.Range(0, ModificationsList.Count())]);
    }
}
