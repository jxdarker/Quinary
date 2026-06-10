using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class UnionUI : MonoBehaviour
{
    [HideInInspector]
    public Union Union;

    //UI
    public Transform TextEditor1;
    public Transform TextEditor2;
    public Transform BooleanEditor;
    public Transform TypeButtons;
    public void Initialize(Union union)
    {
        Union = union;
        UpdateAppearance();
    }
    public void UpdateAppearance()
    {
        (bool Text1En, bool Text2En, bool BooleanEn) = Union.ParamType switch
        {
            ParamType.Boolean => (false, false, true),
            ParamType.Vector => (true, true, false),
            ParamType.Target => (false, false, false),
            _ => (true, false, false),
        };

        TextEditor1.gameObject.SetActive(Text1En);
        TextEditor2.gameObject.SetActive(Text2En);
        BooleanEditor.gameObject.SetActive(BooleanEn);
        InitialText();
        SetBooleanImage();

        var index = Union.ParamType switch
        {
            ParamType.Boolean => 3,
            ParamType.Number => 1,
            ParamType.Scale => 2,
            ParamType.Target => 4,
            _ =>0,
        };
        for (int i =0;i<5;i++)
        {
            TypeButtons.GetChild(i).GetComponent<Image>().color = i == index ? Color.white : Color.gray;
        }
    }

    public void SetType(int i)
    {
        var t = (ParamType)i;
        Union.ParamType = t;
        Union.Data = t switch
        {
            ParamType.Number => default(int),
            ParamType.Vector => default(Vector2),
            ParamType.Boolean => default(bool),
            ParamType.Target => default(Target),
            ParamType.Scale => default(float),
            _ => null
        };
        UpdateAppearance();
    }
    public void OnBooleanClick()
    {
        Union.Data = !Union.GetBoolean();
        UpdateAppearance();
    }
    public void OnEndEdit()
    {
        string str1 = TextEditor1.Find("Text").GetComponent<Text>().text;
        string str2 = TextEditor2.Find("Text").GetComponent<Text>().text;

        if (Union.ParamType is ParamType.Number)
        {
            Union.Data = int.TryParse(str1, out var result1) ? result1 : 0;
        }
        else if (Union.ParamType is ParamType.Scale)
        {
            Union.Data = float.TryParse(str1, out var result1) ? result1 : 0;
        }
        else if (Union.ParamType is ParamType.Vector)
        {
            Union.Data = float.TryParse(str1, out var result1) && float.TryParse(str2, out var result2) ? new Vector2(result1, result2) : Vector2.zero;
        }
        InitialText();
    }
    public void InitialText()
    {
        InputField str1 = TextEditor1.GetComponent<InputField>();
        InputField str2 = TextEditor2.GetComponent<InputField>();

        if (Union.ParamType is ParamType.Number)
        {
            str1.text = Union.GetNumber().Value.ToString();
        }
        else if (Union.ParamType is ParamType.Scale)
        {
            str1.text = Union.GetScale().Value.ToString();
        }
        else if (Union.ParamType is ParamType.Vector)
        {
            str1.text = Union.GetVector().Value.x.ToString();
            str2.text = Union.GetVector().Value.y.ToString();
        }
    }
    public void SetBooleanImage()
    {
        if (Union.ParamType is ParamType.Boolean)
        {
            BooleanEditor.GetChild(0).GetComponent<Image>().sprite = Addressables.LoadAssetAsync<Sprite>($"UI/BooleanIcon[{Union.GetBoolean().Value}]").WaitForCompletion();
        }
    }
}
