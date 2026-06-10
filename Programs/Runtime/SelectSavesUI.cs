using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.SceneManagement;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class SelectSavesUI : MonoBehaviour
{
    [AssetsOnly]
    public GameObject SavePrefab;
    public Transform SavesRoot;
    [AssetsOnly]
    public GameObject CharacterPrefab;
    public Transform CharacterRoot;

    private void Start()
    {
        foreach(var name in GameManager.Instance.GetAllSaves())
        {
            var go = Instantiate(SavePrefab, SavesRoot);
            go.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmString("SaveName").Value = name[0..^4];
        }
        foreach (var character in Addressables.LoadAssetsAsync<CharacterDefinition>("Character").WaitForCompletion())
        {
            var go = Instantiate(CharacterPrefab, CharacterRoot);
            go.GetComponent<PlayMakerFSM>().FsmVariables.GetFsmObject("Character").Value = character;
            go.GetComponent<Image>().sprite = character.Icon;
        }
    }
}
