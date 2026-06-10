#if UNITY_EDITOR

using UnityEngine;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector.Editor.Drawers;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
using UnityEditor;
using Sirenix.OdinInspector;
using System.Collections.Generic;

public class ItemStackMartixDrawer<TArray> : TwoDimensionalArrayDrawer<TArray, ItemStack>
    where TArray : System.Collections.IList
{
    protected override TableMatrixAttribute GetDefaultTableMatrixAttributeSettings()
    {
        return new TableMatrixAttribute()
        {
            SquareCells = true,
            ResizableColumns = false,
            Transpose = true,
        };
    }

    protected override ItemStack DrawElement(Rect rect, ItemStack value)
    {

        var id = DragAndDropUtilities.GetDragAndDropId(rect);
        DragAndDropUtilities.DrawDropZone(rect, value?.GetIcon(), null, id); // Draws the drop-zone using the items icon.

        if (value != null)
        {
            GUIStyle headStyle = new GUIStyle();
            headStyle.fontSize = 16;
            headStyle.fontStyle = FontStyle.Bold;

            var countRect = rect.Padding(4).AlignBottom(20);
            var EditRect = new Rect(rect.x, rect.y, 20, 20);
            if (GUI.Button(EditRect, "E"))
            {
                var editor = ItemStackEditor.GetWindow<ItemStackEditor>();
                editor.itemstack = value;
                editor.Show();
                Event.current.Use();
            }

            GUI.Label(countRect, value.amount + " / " + (value.definition?.MaxStackSize ?? 0), headStyle);
        }
        else
        {
            if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
            {
                value = new ItemStack(null, 1);
                GUI.changed = true;
                Event.current.Use();
            }
        }

        value = DragAndDropUtilities.DropZone(rect, value);
        
        value = DragAndDropUtilities.DragZone(rect, value, true, true);                         

        return value;
    }

    protected override void DrawPropertyLayout(GUIContent label)
    {
        base.DrawPropertyLayout(label);

        // Draws a drop-zone where we can destroy items.
        var rect = GUILayoutUtility.GetRect(0, 40).Padding(2);
        var id = DragAndDropUtilities.GetDragAndDropId(rect);
        DragAndDropUtilities.DrawDropZone(rect, null as UnityEngine.Object, null, id);
        DragAndDropUtilities.DropZone<ItemStack>(rect, null, false, id);
    }

}
#endif
