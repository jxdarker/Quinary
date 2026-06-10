using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Effects;

public class EffectableEntity : SerializedMonoBehaviour, IFlammable
{
    public event Action OnEffectsChange;
    public event Action<EffectableEntity, EffectInstance> OnEffectStart;
    public event Action<EffectableEntity, EffectInstance> OnEffectEnd;

    [SerializeField]
    public List<EffectInstance> EffectList { get; private set; }
    public List<Effect> PreventEffects;

    public void FixedUpdate()  
    {
        for (int i = EffectList.Count - 1; i >= 0; i--) //從後向前才不會出現index的問題
        {
            EffectInstance inst = EffectList[i];
            if (!inst.PauseCountdown) // 以後 duration = - 1 不為永久效果
            {
                inst.duration -= Time.fixedDeltaTime;
                if (inst.duration <= 0) RemoveEffect(i);
                else EffectList[i] = inst;
            }
        }
    }
    public bool HasEffect(Effect effect)
    {
        return EffectList.Where(x => x.effect == effect).Count() > 0;
    }
    public bool HasEffect(string effect)
    {
        return EffectList.Where(x => x.effect.name == effect).Count() > 0;
    }
    public void AddEffect(Effect effect, float duration, bool permenant = false)
    {
        if (!HasEffect(effect) && !PreventEffects.Contains(effect))
        {
            var inst = new EffectInstance(effect, duration);
            if (permenant) inst.PauseCountdown = true;
            if (effect.DuringEffectFeedback != null) inst.DuringEffectFeedback = Instantiate(effect.DuringEffectFeedback, transform.position, Quaternion.identity, effect.InstantiateFeedbackInLocal ? transform : null);

            inst.effect.OnStart(this, inst);

            EffectList.Add(inst);

            OnEffectStart?.Invoke(this, inst);
            OnEffectsChange?.Invoke();
        }
    }

    public void RemoveEffect(EffectInstance inst)
    {
        if (inst.DuringEffectFeedback != null)
        {
            inst.DuringEffectFeedback.GetComponent<PlayMakerFSM>()?.SendEvent("OnEffectEnd");
        }

        OnEffectEnd?.Invoke(this, inst);

        inst.effect.OnEnd(this, inst);
        EffectList.Remove(inst);

        OnEffectsChange?.Invoke();
    }
    public void RemoveEffect(Effect effect)
    {
        var e = EffectList.Find(x => x.effect == effect);
        RemoveEffect(e);
    }
    private void RemoveEffect(int index)
    {
        var eff = EffectList[index];
        RemoveEffect(eff);
    }
    public void ProlongEffect(EffectInstance inst)
    {
        ProlongEffect(inst.effect, inst.duration);
    }
    public void ShortenEffect(EffectInstance inst)
    {
        ShortenEffect(inst.effect, inst.duration);
    }
    public void ProlongEffect(Effect effect, float duration)
    {
        var index = EffectList.FindIndex(x => x.effect == effect);
        if (index != -1)
        {
            var m = EffectList[index];
            if (duration == -1) m.duration = -1;
            else m.duration += duration;
            EffectList[index] = m;
            OnEffectsChange?.Invoke();
        }
        else
        {
            AddEffect(effect, duration);
            //OnEffectChange執行過了
        }

    }
    public void ShortenEffect(Effect effect, float duration = -1)
    {
        var index = EffectList.FindIndex(x => x.effect == effect);
        if (index != -1)
        {
            if (duration > EffectList[index].duration)
            {
                RemoveEffect(index); //OnEffectChange執行過了
            }
            else
            {
                var m = EffectList[index];
                m.duration -= duration;
                EffectList[index] = m;
                OnEffectsChange?.Invoke();
            }
        }

    }
    public EffectInstance FindEffect(Effect effect)
    {
        var list = EffectList.Where(x => x.effect == effect);
        return list.Count() > 0 ? list.First() : null;
    }
    public EffectInstance FindEffect(string effect)
    {
        var list = EffectList.Where(x => x.effect.name == effect);
        return list.Count() > 0 ? list.First() : null;
    }
    public void Ignite()
    {
        var eff = Effect.GetEffect("Overheating");
        ProlongEffect(eff, 0.05f);
    }

    public void PutOut()
    {
        var eff = Effect.GetEffect("Overheating");
        RemoveEffect(eff);
    }
}

