using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "AfterRandomTime", story: "After [Min] to [Max] Seconds", category: "Conditions", id: "41a8c7e40206275d5de5871bb6314761")]
public partial class AfterRandomTimeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<float> Min;
    [SerializeReference] public BlackboardVariable<float> Max;
    private float m_Timer = 0.0f;
    public override bool IsTrue()
    {
        m_Timer -= Time.fixedDeltaTime;

        if (m_Timer <= 0)
        {
            return true;
        }

        return false;
    }

    public override void OnStart()
    {
        m_Timer = UnityEngine.Random.Range(Min, Max);
    }
}
