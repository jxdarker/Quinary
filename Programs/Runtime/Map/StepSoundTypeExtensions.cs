using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

public static class StepSoundTypeExtensions
{
    public static GameObject GetSoundFeedback(this StepSoundType type, bool IsRun)
    {
        var str2 = IsRun ? "Run" : "Walk";
        return Addressables.LoadAssetAsync<GameObject>(type.ToString() + str2 + "Footstep").WaitForCompletion();
    }
}
