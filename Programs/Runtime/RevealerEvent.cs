using FOW;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class RevealerEvent : SerializedMonoBehaviour
{
    public HashSet<FogOfWarHider> previousHiders = new();
    private FogOfWarRevealer fogRevealer;
    void Awake()
    {
        fogRevealer = transform.Find("Revealer").GetComponent<FogOfWarRevealer>();
    }
    void FixedUpdate()
    {
        var currentHiders = fogRevealer.HidersSeen;

        // 找出新增的 (在 current 中但不在 previous 中)
        foreach (var hider in currentHiders)
        {
            if (!previousHiders.Contains(hider))
            {
                hider.GetComponent<HiderEntity>()?.OnReveal(gameObject);
                previousHiders.Add(hider);
            }
        }

        // 找出移除的 (在 previous 中但不在 current 中)
        var removedHiders = new List<FogOfWarHider>();
        foreach (var hider in previousHiders)
        {
            if (!currentHiders.Contains(hider))
            {
                hider.GetComponent<HiderEntity>()?.OnHide(gameObject);
                removedHiders.Add(hider);
            }
        }

        // 從 previousHiders 中移除那些已經不存在的
        foreach (var hider in removedHiders)
        {
            previousHiders.Remove(hider);
        }
    }
}
