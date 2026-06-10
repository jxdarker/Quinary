using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntitySummonRecipe : AbstractAssemblingRecipe
{
    public GameObject Output;
    public Sprite OutputIcon;
    public override void OnCraft(ICraftStation CraftStation, GameObject ui)
    {
        var go = Instantiate(Output, CraftStation.GetFacility().transform.position, Quaternion.identity);
        var com = go.GetComponent<CommandableEntity>();
        var con = go.GetComponent<ControllableEntity>();
        if (com) com.SetOwner(ui.GetComponent<BaseUI>().User);
        if (con) con.Owner = ui.GetComponent<BaseUI>().User;
    }
    public override Sprite GetIcon()
    {
        return OutputIcon;
    }
}