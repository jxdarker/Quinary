using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class PartEditor : OdinMenuEditorWindow
{
    [MenuItem("Quinary/Part Editor")]
    private static void OpenWindow()
    {
        GetWindow<PartEditor>().Show();
    }

    protected override OdinMenuTree BuildMenuTree()
    {
        var tree = new OdinMenuTree();
        tree.Selection.SupportsMultiSelect = false;

        foreach (var t in GetAllScript())
        {
            tree.AddAllAssetsAtPath(t.Name, "Assets/Quinary/GameDefinition/Part", t, true, true);
        }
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
                g.type = typeof(PartDefinition);
                g.folder = "Part";
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Rename")))
            {
                var g = GetWindow<ScriptableObjectRenamer>();
                g.folder = "Part";
                g.NewName = selected.Name;
                g.Name = selected.Name;
                g.Show();
            }
            if (SirenixEditorGUI.ToolbarButton(new GUIContent("Remove")))
            {
                AssetDatabase.DeleteAsset("Assets/Asset/Part/" + selected.Name + ".asset");
            }
        }
        SirenixEditorGUI.EndHorizontalToolbar();
    }
    private IEnumerable<Type> GetAllScript()
    {
        return AssemblyUtilities.GetTypes(AssemblyUtilities.GetAssemblyCategory(Assembly.GetAssembly(typeof(PartDefinition)))).Where(x => x.IsClass && x.InheritsFrom(typeof(PartDefinition)));
    }
}