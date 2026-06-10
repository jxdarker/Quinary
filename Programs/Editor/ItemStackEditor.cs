#if UNITY_EDITOR

using UnityEngine;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector.Editor.Drawers;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using UnityEditor;
using Sirenix.OdinInspector;

public class ItemStackEditor : OdinEditorWindow
{
    public ItemStack itemstack;
    private static void OpenWindow()
    {
        GetWindow<ItemStackEditor>().Show();
    }

    [Button(ButtonSizes.Medium)]
    public void Done()
    {
        Event.current.Use();
        GUI.changed = true;
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Close();
    }
}
#endif
