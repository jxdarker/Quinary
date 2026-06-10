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

public class CharacterEditor : OdinMenuEditorWindow
{
    [MenuItem("Quinary/Character Editor")]
    private static void OpenWindow()
    {
        GetWindow<CharacterEditor>().Show();
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        var tree = new OdinMenuTree();
        tree.Selection.SupportsMultiSelect = false;

        tree.AddAllAssetsAtPath("Characters", "Assets/Quinary/GameDefinition/Character", typeof(CharacterDefinition), true, true);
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
                g.type = typeof(CharacterDefinition);
                g.folder = "Character";
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Rename")))
            {
                var g = GetWindow<ScriptableObjectRenamer>();
                g.folder = "Character";
                g.NewName = selected.Name;
                g.Name = selected.Name;
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Remove")))
            {
                AssetDatabase.DeleteAsset("Assets/Asset/Character/" + selected.Name + ".asset");
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }
}