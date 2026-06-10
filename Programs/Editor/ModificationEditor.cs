using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class ModificationEditor : OdinMenuEditorWindow
{
    [MenuItem("Quinary/Modification Editor")]
    private static void OpenWindow()
    {
        GetWindow<ModificationEditor>().Show();
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        var tree = new OdinMenuTree();
        tree.Selection.SupportsMultiSelect = false;

        tree.AddAllAssetsAtPath("Modifications", "Assets/Quinary/GameDefinition/Modification", typeof(Modification), true, true);
        tree.SortMenuItemsByName();
        return tree;
    }
    private void AddDragHandles(OdinMenuItem menuItem)
    {
        menuItem.OnDrawItem += x => DragAndDropUtilities.DragZone(menuItem.Rect, menuItem.Value, false, false);
    }

    protected override void OnBeginDrawEditors()
    {
        var selected = this.MenuTree.Selection.FirstOrDefault();
        var toolbarHeight = this.MenuTree.Config.SearchToolbarHeight;

        // Draws a toolbar with the name of the currently selected menu item.
        SirenixEditorGUI.BeginHorizontalToolbar(toolbarHeight);
        {
            if (selected != null)
            {
                GUILayout.Label(selected.Name);
            }

            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Create")))
            {
                var g = GetWindow<ScriptableObjectCreator>();
                g.type = typeof(Modification);
                g.folder = "Modification";
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Rename")))
            {
                var g = GetWindow<ScriptableObjectRenamer>();
                g.folder = "Modification";
                g.NewName = selected.Name;
                g.Name = selected.Name;
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Remove")))
            {
                AssetDatabase.DeleteAsset("Assets/Asset/Modification/" + selected.Name + ".asset");
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }
}