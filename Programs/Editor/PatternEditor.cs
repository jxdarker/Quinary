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

public class PatternEditor : OdinMenuEditorWindow
{
    [MenuItem("Quinary/Pattern Editor")]
    private static void OpenWindow()
    {
        GetWindow<PatternEditor>().Show();
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        var tree = new OdinMenuTree();
        tree.Selection.SupportsMultiSelect = false;

        tree.AddAllAssetsAtPath("Patterns/Attribute", "Assets/Quinary/GameDefinition/Pattern/Attribute", typeof(PatternDefinition), true, true);
        tree.AddAllAssetsAtPath("Patterns/Behavior", "Assets/Quinary/GameDefinition/Pattern/Behavior", typeof(PatternDefinition), true, true);
        tree.AddAllAssetsAtPath("Patterns/Modifier", "Assets/Quinary/GameDefinition/Pattern/Modifier", typeof(PatternDefinition), true, true);
        tree.AddAllAssetsAtPath("Patterns/Operator", "Assets/Quinary/GameDefinition/Pattern/Operator", typeof(PatternDefinition), true, true);
        tree.AddAllAssetsAtPath("Patterns/Processor", "Assets/Quinary/GameDefinition/Pattern/Processor", typeof(PatternDefinition), true, true);
        tree.AddAllAssetsAtPath("Patterns/Fault", "Assets/Quinary/GameDefinition/Pattern/Fault", typeof(PatternDefinition), true, true);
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
                g.type = typeof(PatternDefinition);
                g.folder = "Pattern";
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Rename")))
            {
                var g = GetWindow<ScriptableObjectRenamer>();
                g.folder = "Pattern";
                g.NewName = selected.Name;
                g.Name = selected.Name;
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Remove")))
            {
                AssetDatabase.DeleteAsset("Assets/Asset/Pattern/" + selected.Name + ".asset");
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }
}