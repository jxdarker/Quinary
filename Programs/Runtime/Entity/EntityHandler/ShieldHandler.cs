using System;
using UnityEngine;

public class ShieldHandler : MonoBehaviour
{
    public int MaxShieldCharge;
    public int ShieldCharge;
    private float _counter;
    public float ShieldChargeTimeCost;
    public float ShieldRegenPause;
    public bool Charging;

    public event Action<int> OnShieldChargeChange;

    void FixedUpdate()
    {
        if (Charging && ShieldCharge < MaxShieldCharge)
        {
            if (_counter >= ShieldChargeTimeCost)
            {
                ShieldCharge += 1;
                _counter = 0;
                OnShieldChargeChange?.Invoke(ShieldCharge);
            }
            _counter += Time.fixedDeltaTime;
        }
    }

    public void Set(int MaxShieldCharge, float ShieldChargeSpeed, float ShieldRegenPause)
    {
        ShieldChargeTimeCost = 1 / ShieldChargeSpeed;
        this.MaxShieldCharge = MaxShieldCharge;
        this.ShieldRegenPause = ShieldRegenPause;
        this.ShieldCharge = 0;
        Charging = true;
        _counter = 0;
    }
    public void Stop()
    {
        Charging = false;
    }
    public void Defense(ref int damage)
    {
        if (ShieldCharge > 0)
        {
            if (ShieldCharge >= damage)
            {
                ShieldCharge -= damage;
                //OnDefense
            }
            else
            {
                ShieldCharge = 0;
                //OnBreak
            }

            OnShieldChargeChange?.Invoke(ShieldCharge);
            damage = 0;
        }
        _counter = -ShieldRegenPause;  // 重置護盾回復計時器
    }

    public static ShieldHandler Get(GameObject go)
    {
        return go.transform.Find("ShieldHandler")?.GetComponent<ShieldHandler>();
    }
}
