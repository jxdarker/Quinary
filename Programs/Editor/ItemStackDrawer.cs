using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemStackAttributeDrawer : OdinAttributeDrawer<ItemStackAttribute, ItemStack>
{
	protected override void DrawPropertyLayout(GUIContent label)
	{
        var value = ValueEntry.SmartValue;
        Rect rect = EditorGUILayout.GetControlRect(false, 80).SetSize(80);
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
    }
}
