using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZetanStudio;
using ZetanStudio.DialogueSystem;

public class DeliverItemNode : DialogueNode, IManualNode, ISoloMainOptionNode
{
    public ItemDefinition RequireItem;
    public int MaxStability;
    public override bool IsValid => true;
    public DeliverItemNode()
    {
        options = new DialogueOption[] { new DialogueOption(false, "ValidItem"), new DialogueOption(false, "InvalidItem") };
    }

    public void DoManual(DialogueHandler handler)
    {
        if (GameManager.Instance.OpeningGui.name == "Empty")
        {
            GameManager.Instance.SwitchGui("DeliverItem");
        }
        var ui = GameManager.Instance.OpeningGui.GetComponent<DeliverUI>();
        var storage = ui.Facility.GetComponent<StorageFacility>().storage[0];

        ui.Handler = handler;
        storage.OnStorageChange += Check;

        void Check()
        {
            if (IsRight(storage.Items[0, 0]))
            {
                if (GameManager.Instance.OpeningGui.name != "Empty")
                {
                    GameManager.Instance.SwitchGui("Empty");
                }
                handler.ContinueWith(this[0].Next);
            }
            else
            {
                handler.ContinueWith(this[1].Next);
            }
        }
    }
    private bool IsRight(ItemStack stack)
    {
        return stack is not null && RequireItem == stack?.definition && stack is IModular m && m.GetStabilityAndMesatude(stack).stability <= MaxStability;
    }

#if UNITY_EDITOR
    public override bool CanConnectFrom(DialogueNode from, DialogueOption option) => true;
#endif
}