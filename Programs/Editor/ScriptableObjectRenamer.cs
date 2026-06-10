#if UNITY_EDITOR

using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;


public class ScriptableObjectRenamer : OdinEditorWindow
{
    private static void OpenWindow()
    {
        GetWindow<ScriptableObjectRenamer>().Show();
    }
    public string folder;
    [HideInInspector]
    public string Name;
    public string NewName;
    [Button(ButtonSizes.Medium)]
    public void RenameItem()
    {
        AssetDatabase.RenameAsset("Assets/Asset/" + folder + "/" + Name + ".asset", "Assets/Asset/" + folder + "/" + NewName + ".asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Close();
    }

}
#endif
