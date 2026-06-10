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


public class ScriptableObjectCreator : OdinEditorWindow
{
    private static void OpenWindow()
    {
        GetWindow<ScriptableObjectCreator>().Show();
    }
    [HideInInspector]
    public Type type;
    public string folder;
    public string Name;
    [ValueDropdown("GetAllScript")]
    public Type ItemType;
    [Button(ButtonSizes.Medium)]
    public void CreateNewItem()
    {
        var obj = ScriptableObject.CreateInstance(ItemType);
        AssetDatabase.CreateAsset(obj, "Assets/Quinary/GameDefinition/" + folder + "/" + Name + ".asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Close();
    }
    private IEnumerable<Type> GetAllScript()
    {
        return AssemblyUtilities.GetTypes(AssemblyTypeFlags.CustomTypes).Where(x => x.IsClass && !x.IsAbstract && x.InheritsFrom(type));

    }

}
#endif
