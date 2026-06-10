using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class ItemInfo : MonoBehaviour
{
    public Image Sprite;
    public LocalizeStringEvent lsename;
    public LocalizeStringEvent lsedesc;
    public Text Text;
    public bool Mode; //0能力 1故事
    private ItemStack stack;
    public Button button;
    public bool ShowButton;
    public Scrollbar Scrollbar;
    public void SwitchMode()
    {
        Mode = !Mode;
        UpdatePreference(stack);
    }
    public void UpdatePreference(ItemStack stack)
    {
        if (ShowButton) button.gameObject.SetActive(true);
        lsename.StringReference.TableEntryReference = stack.definition.GetUnlocalizedNameKey();
        Sprite.SetSprite(stack.GetIcon());
        if (Mode)
        {
            lsedesc.RefreshString();
            lsedesc.StringReference.TableEntryReference = stack.definition.GetUnlocalizedDescKey();
        }
        else
        {
            Text.text = GetStatsString(stack);
        }
        if (Scrollbar)
        {
            Scrollbar.value = 0;
        }
    }
    public string GetStatsString(ItemStack stack)
    {
        string ans ="";
        if (stack != null && stack.definition)
        {
            var statslist = stack.definition.GetStatsDisplay(stack);
            foreach (var stats in statslist)
            {
                ans = ans + SingleSentence(stats) +"\n";
            }
        }
        ans.TrimEnd();
        return ans;

        string SingleSentence(ItemStats stats)
        {
            var database = LocalizationSettings.StringDatabase;
            var valSentence = "";
            foreach (var val in stats.Values)
            {
                valSentence += (stats.NeedLocalized ? database.GetLocalizedString(stats.StringTableName, val) : val) + ", ";
            }
            valSentence = valSentence.Substring(0, valSentence.Length - 2);
            return database.GetLocalizedString("ItemStatsName", stats.Name) + ":" + valSentence;
        }
    }
    /*
     * 廣播
     */
    public void OnItemSlotClicked(ItemStack stack)
    {
        this.stack = stack;
        UpdatePreference(stack);
    }
    public void OnClickItemStock(InfinityItemStock stock)
    {
        this.stack = new ItemStack(stock.definition);
        UpdatePreference(stack);
    }
}
