using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Destructible2D;
using Sirenix.OdinInspector;
using System.Linq;

public class LaserFeedback : MonoBehaviour
{
    public LineRenderer line => GetComponent<LineRenderer>();
    public GameObject shooter;
    public GameObject hitted;
    public ItemStack stack;
    public LayerMask mask;
    private float _damageCounter;
    private float _powerCostCounter;
    private ContactFilter2D _cf;
    private List<RaycastHit2D> _list = new();
    public bool Destruct;
    [ShowIf("Destruct")]
    public Vector2 Size;
    [ShowIf("Destruct")]
    public Texture2D AlphaShape;

    public void Start()
    {
        _cf = new ContactFilter2D();
        _cf.useTriggers = false;
        _cf.layerMask = mask;
    }
    public void Initialize(ItemStack stack, GameObject assaulter)
    {
        this.stack = stack;
        this.shooter = assaulter;
    }

    public void FixedUpdate()
    {
        var handler = DischargeHandler.Get(shooter);
        Vector3 pos;
        GameObject newhitted = null;
        RaycastHit2D hitInfo;
        if (Physics2D.Raycast(handler.transform.position, handler.transform.rotation.QuatToDir(), _cf, _list, 100) != 0)
        {
            hitInfo = _list.First();
            pos = hitInfo.point;
            newhitted = hitInfo.transform?.gameObject;
        }
        else
        {
            hitInfo = new();
            pos = handler.transform.position + (handler.transform.rotation.QuatToDir() * 100).ZeroZ();
        }

        var laseritem = stack.definition as ILaserItem;
        line.SetPosition(0, handler.transform.position);
        line.SetPosition(1, pos);
        line.widthCurve = AnimationCurve.Constant(0, 1, laseritem.GetLaserWidth(stack));

        if (newhitted)
        {
            if (hitted != newhitted)
            {
                hitted = newhitted;
                _damageCounter = 0f;
            }

            var effectable = shooter.GetComponent<EffectableEntity>();
            var overclockbonus = effectable.HasEffect("Overclock") ? 0.5f : 0;
            _damageCounter += Time.fixedDeltaTime;


            if (_damageCounter >= laseritem.GetDamageTime(stack) - overclockbonus)
            {
                if (Destruct) D2dQuinaryUtilities.Paint(newhitted.transform.GetComponent<D2dDestructible>(), D2dDestructible.PaintType.Cut, hitInfo.point, Size, null, AlphaShape);
                var he = newhitted.GetComponent<HealthEntity>();
                if (he)
                {
                    laseritem.OnDamageTick(stack, shooter, hitted);
                }
                _damageCounter = 0f;
            }
        }
        else _damageCounter = 0f;

        UpdatePower(stack, shooter);
    }
    private void UpdatePower(ItemStack stack, GameObject shooter)
    {
        var lasergun = stack.definition as LaserGun;
        if (lasergun)
        {
            _powerCostCounter += Time.fixedDeltaTime;
            var time = 1f / lasergun.GetPowerConsumeSpeed(stack);
            if (stack.CanUpdatePower(-1))
            {
                if (_powerCostCounter > time)
                {
                    stack.UpdatePower(-1);
                    _powerCostCounter = 0;
                }
            }
            else
            {
                lasergun.DischargeEnd(stack, shooter);
            }
        }
    }
}
