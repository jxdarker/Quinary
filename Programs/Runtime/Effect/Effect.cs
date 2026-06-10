using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class Effect : SerializedScriptableObject
{
    [PreviewField]
    [AssetSelector(Paths = "Assets/Quinary/Textures/Trap")]
    public Sprite Icon;
    public GameObject DuringEffectFeedback;
    public bool InstantiateFeedbackInLocal = true;
    public virtual void OnStart(EffectableEntity gameObject, EffectInstance instance)
    {

    }
    public virtual void OnEnd(EffectableEntity gameObject, EffectInstance instance)
    {

    }
    public static Effect GetEffect(string name)
    {
        return Addressables.LoadAssetAsync<Effect>("Effect/" + name).WaitForCompletion();
    }
    public static bool operator ==(Effect a, Effect b)
    {
        return a?.name == b?.name;
    }
    public static bool operator !=(Effect a, Effect b)
    {
        return !(a == b);
    }
}
