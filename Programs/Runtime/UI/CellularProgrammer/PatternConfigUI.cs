using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class PatternConfigUI : BaseUI
{
    [HideInInspector]
    public PatternConfig Config;

    //UI

    public Transform ParamButtons;
    public Transform TextEditor1;
    public Transform TextEditor2;
    public Transform ColorEditor;
    public Transform BooleanEditor;
    public GameObject ChangeMode;
    public bool Mode;// false Input true Port

    public void Initialize(PatternConfig config,string name)
    {
        Config = config;
        GetComponent<LocalizeStringEvent>().StringReference.TableEntryReference = name;
        InitialText();
        SetBooleanImage();
        UpdateAppearance();
    }
    public void UpdateAppearance()
    {
        (bool ModeEn, bool ParamEn, bool Text1En, bool Text2En, bool ColorEn, bool BooleanEn) = Config switch
        {
            FlowConfig or ModifyConfig => (false, true, false, false, false, false),
            ColorConfig => (false, false, false, false, true, false),
            BooleanConfig => (true, Mode, false, false, false, true),
            VectorConfig => (true, Mode, !Mode, !Mode, false, false),
            _ => (true, Mode, !Mode, false, false, false),
        };

        ChangeMode.SetActive(ModeEn);
        ParamButtons.gameObject.SetActive(ParamEn);
        TextEditor1.gameObject.SetActive(Text1En);
        TextEditor2.gameObject.SetActive(Text2En);
        ColorEditor.gameObject.SetActive(ColorEn);
        BooleanEditor.gameObject.SetActive(BooleanEn);

        for (int i = 0; i < 4; i++)
        {
            ParamButtons.GetChild(i).GetComponent<Image>().sprite = Addressables.LoadAssetAsync<Sprite>($"UI/ConfigIcon[{frontWord(i + 1) + midWord(i + 1) + backWord(i + 1)}]").WaitForCompletion();
        }

        string frontWord(int i) => Config switch{
             FlowConfig=> "Process",
             ModifyConfig => "Modify",
             ParamConfig => "Param",
             _ => "Process"
        };
        string midWord(int i) => (int)Config.port == i ? "" : "None";
        string backWord(int i) => ((PortEnum)i).ToString();
    }

    /*
     * ¼s¼½
     */
    public void OnPortClick(PortEnum e)
    {
        Config.port = e;
        GameManager.Instance.OpeningGui.BroadcastMessage("OnConfigChange", Config);
        UpdateAppearance();
    }
    public void OnColorClick(SpecifiedColor c)
    {
        if (Config is ColorConfig colorConfig)
        {
            colorConfig.Color = c;
            GameManager.Instance.OpeningGui.BroadcastMessage("OnConfigChange", Config);
            UpdateAppearance();
        }
    }
    public void OnParamInputModeClick()
    {
        Mode = !Mode;
        Config.port = PortEnum.Self;
        GameManager.Instance.OpeningGui.BroadcastMessage("OnConfigChange", Config);
        UpdateAppearance();
    }
    public void OnBooleanClick()
    {
        if (Config is BooleanConfig booleanConfig)
        {
            booleanConfig.data = !booleanConfig.data;
            GameManager.Instance.OpeningGui.BroadcastMessage("OnConfigChange", Config);
            SetBooleanImage();
            UpdateAppearance();
        }
    }
    public void OnEndEdit()
    {
        string str1 = TextEditor1.Find("Text").GetComponent<Text>().text;
        string str2 = TextEditor2.Find("Text").GetComponent<Text>().text;

        if (Config is NumberConfig numberConfig)
        {
            numberConfig.data = int.TryParse(str1, out var result1) ? result1 : 0;
        }
        else if (Config is ScaleConfig scaleConfig)
        {
            scaleConfig.data = float.TryParse(str1, out var result1) ? result1 : 0;
        }
        else if (Config is VectorConfig vectorConfig)
        {
            vectorConfig.data = float.TryParse(str1, out var result1) && float.TryParse(str2, out var result2) ? new Vector2(result1, result2) : Vector2.zero;
        }
        GameManager.Instance.OpeningGui.BroadcastMessage("OnConfigChange", Config);
    }
    public void InitialText()
    {
        if (Config.port == PortEnum.Self)
        {
            InputField str1 = TextEditor1.GetComponent<InputField>();
            InputField str2 = TextEditor2.GetComponent<InputField>();

            if (Config is NumberConfig numberConfig)
            {
                str1.text = numberConfig.data.ToString();
            }
            else if (Config is ScaleConfig scaleConfig)
            {
                str1.text = scaleConfig.data.ToString();
            }
            else if (Config is VectorConfig vectorConfig)
            {
                str1.text = vectorConfig.data.x.ToString();
                str2.text = vectorConfig.data.y.ToString();
            }
        }
        else
        {
            Mode = true;
        }
    }
    public void SetBooleanImage()
    {
        if(Config is BooleanConfig booleanConfig)
        {
            BooleanEditor.GetChild(0).GetComponent<Image>().sprite = Addressables.LoadAssetAsync<Sprite>($"UI/BooleanIcon[{booleanConfig.data}]").WaitForCompletion();
        }
    }
}
