using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Patterns;
using FlowTags;
using Sirenix.OdinInspector;
using Random = UnityEngine.Random;

/*
 * 和電路執行有關
 */
public class PlayerCellularCompiler : SerializedMonoBehaviour
{
    public Vector2Int CurrentPosition;
    public Pattern CurrentPattern => board.Patterns.GetPattern(CurrentPosition);
    public ChipTag board => GetComponent<PlayerInventory>().Chip.tags.GetChipTag();
    public PlayMakerFSM fsm;
    public List<FlowTag> Flags = new();
    private Coroutine _flowCoroutine;
    /*
     * 機制
     */
    public int ExtraPower;
    public int ReductionPressure;
    public int MaxReductionPressure;
    public void OnFlowing()
    {
        IProcessor nowp = CurrentPattern?.Definition as IProcessor;
        _flowCoroutine = StartCoroutine(Flowing(nowp));
    }
    public void FlowToNext()
    {
        var next = (CurrentPattern?.Definition as IProcessor).NextPosition(this, board, CurrentPattern, CurrentPosition);

        Debug.Log("next" + next.ToString());

        if (board.Patterns.GetPattern(next) == null || next == CurrentPosition) ThrowProcessTruncatedException(CurrentPattern, CurrentPosition);
        else FlowTo(next);
    }
    public void FlowTo(Vector2Int pos)
    {
        CurrentPosition = pos;
    }

    /*
     * 設置狀態
     */
    public void TriggerButton(SkillColor color)
    {
        var blist = board.Patterns.Find(p => p.Definition is Button && p.Definition.name == color.ToString() + "Button");
        if (blist.Count() > 1)
        {
            ThrowAmbiguousProcessException(blist.Select(x => x.Pos));
        }
        else if (blist.Count() == 1)
        {
            var first = blist.First();
            var button = first.Pattern.Definition as Button;
            var startpos = button.ModifyPosition(this, board, first.Pattern, first.Pos);
            var begin = board.Patterns.GetPattern(startpos);
            if (begin.Definition is Begin)
            {
                CurrentPosition = startpos;
                fsm.SendEvent("OnFlowBegin");
            }
        }
    }
    public void EndFlow()
    {
        foreach (var f in Flags) //依照Flag加上Effect
        {
            if (f is CooldownTag cf)
            {
                GetComponent<EffectableEntity>().AddEffect(cf.Color.GetEffect(), cf.Cooldown);
            }
        }

        if(GetComponent<EffectableEntity>().HasEffect(Effect.GetEffect("Focused"))) GetComponent<EffectableEntity>().RemoveEffect(Effect.GetEffect("Focused")); //移除集中
        StopCoroutine(_flowCoroutine);
        ExtraPower = 0;
        ReductionPressure = 0;
        Flags.Clear();
        fsm.SendEvent("OnFlowEnd");
    }
    /*
     * 投出例外
     */
    public void ThrowProcessTruncatedException(Pattern component, Vector2Int pos)    //進程無始無終或是沒電時丟出
    {
        ThrowException("ProcessTruncatedException", pos.ToString(), component.ToString());
    }
    public void ThrowNullDataException(Pattern component, Vector2Int pos, Type type)    //Data沒有或者是不同類型
    {
        ThrowException("NullDataException", pos.ToString(), component.ToString(), type.ToString());
    }
    public void ThrowMisuseBehaviorException(Pattern component, Vector2Int pos)    //誤用手持物品時丟出 或是無此模塊的使用要求
    {
        ThrowException("MisuseBehaviorException", pos.ToString(), component.ToString());
    }
    public void ThrowAmbiguousProcessException(IEnumerable<Vector2Int> list)    //兩個以上可能的運行方向 如裝載了兩個按鈕
    {
        string s = "";
        foreach (var a in list) s += a + ", ";
        ThrowException("AmbiguousProcessException,",s[0..^2]);
    }
    public void ThrowInvalidNumberException(Pattern component, Vector2Int pos) //秒數輸入負數 存取儲物空間輸入負數
    {
        ThrowException("InvalidNumberException", pos.ToString(), component.ToString());
    }
    private void ThrowException(string info, string pos = null, string component = null, string type = null)
    {
        PlayerHUD.Instance.NotificationException(info, component, pos, type);
        GetComponent<EffectableEntity>().ProlongEffect(Effect.GetEffect("Crash"), 3);
        EndFlow();
    }
    private IEnumerator Flowing(IProcessor nowp)
    {
        Debug.Log(CurrentPattern.Definition.ToString() + CurrentPosition.ToString());
        var modifiers = Pattern.GetAllModifier(this, board, CurrentPattern, CurrentPosition);

        //流前魔改
        foreach (var modifier in modifiers)
        {
            if (modifier.m.IsModifiablePattern(this, board, modifier.info)) modifier.m.BeforeFlowIn(this, board, modifier.info);
        }

        yield return nowp.Flowing(this, board, CurrentPattern, CurrentPosition);

        //流後魔改
        foreach (var modifier in modifiers)
        {
            if (modifier.m.IsModifiablePattern(this, board, modifier.info)) modifier.m.AfterFlowOut(this, board, modifier.info);
        }

        fsm.SendEvent("OnFlowFinish");
    }
    /*
     * 計算電量
     */
    public bool UpdatePower(int Amount) //要扣電量就要填負數 回傳true如果可以扣 回傳false如果不行扣
    {
        if (!GetComponent<PlayerStatus>().UpdatePowerIfEnough(Amount))
        {
            ThrowProcessTruncatedException(CurrentPattern, CurrentPosition);
            return false;
        }
        return true;
    }
    /*
     * 計算壓力
     */
    public bool UpdatePressure(int Amount) //要扣壓力就要填負數 回傳true如果加 回傳false如果不行加
    {
        var result = ReductionPressure + Amount;
        if (result > MaxReductionPressure)
        {
            ThrowProcessTruncatedException(CurrentPattern, CurrentPosition);
            return false;
        }
        if (result < 0) result = 0;

        ReductionPressure = result;
        return true;
    }
    /*
     * 缺陷
     */
    public void AddFaultToRandomPosition(Fault fault, bool CanOverwritePattern = false)
    {
        int x = Random.Range(0, 16);
        int y = Random.Range(0, 16);
        board.Patterns[x, y] = new Pattern(fault);
    }
    public void RemoveAllFault()
    {
        for (int i = 0;i<16;i++)
        {
            for (int j = 0; j < 16; j++)
            {
                if (board.Patterns[i, j]?.Definition is Fault)
                {
                    board.Patterns[i, j] = null;
                }
            }
        }
    }
}