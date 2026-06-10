using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Sirenix.OdinInspector;
using System;
using Parts;
using TExtended;
using FOW;

public class PlayerSense : AbstractEntitySense
{
    //嗅覺
    public int Sensitivity;
    public Dictionary<OdorType, float> Intensity = new(_zeroAll);
    public Dictionary<OdorType, float> Fatigue = new(_zeroAll);

    private List<Collider2D> _temp = new();
    private ContactFilter2D _filter = new();

    Dictionary<OdorType, float> _tempIntensity;
    List<(float distance, OdorSource odor)> _ps = new();

    public SmellableType SmellableType;

    protected static readonly Dictionary<OdorType, float> _zeroAll = new()
    {
        { OdorType.Beer, 0 },
        { OdorType.Candy, 0 },
        { OdorType.Pretzel, 0 },
        { OdorType.Cheese, 0 },
        { OdorType.Citrus, 0 },
        { OdorType.Mint, 0 },
        { OdorType.Steak, 0 },
        { OdorType.Salt, 0 },
    };
    protected override void Start()
    {
        base.Start();
        _filter.useTriggers = false;
        _filter.SetLayerMask(LayerMask.GetMask("Entity", "Default", "Player"));
        GetComponent<PlayerInventory>().EquipmentStorage.OnStorageChange += RecalculateSense;
    }
    public void FixedUpdate()
    {
        UpdateOdor();
    }
    public void UpdateOdor()
    {
        if (Sensitivity == 0) return;

        _tempIntensity = new(_zeroAll);
        _ps.Clear();

        Physics2D.OverlapCircle(transform.position, 20, _filter, _temp);

        foreach (var v in _temp)
        {
            //找物體的氣味源
            var oes = v.GetComponent<OdorEmitSource>();
            if (oes && oes.CanSmell(this))
            {
                var source = oes.OnSmell(this);
                var dist = Vector2.Distance(transform.position, v.transform.position);
                _ps.Add((dist, source));
            }

            //找身上的氣味效果
            var effectable = v.GetComponent<EffectableEntity>();
            if (effectable != null)
            {
                var sources = effectable.EffectList.Select(x => x.effect).OfType<OdorEmitSource>();
                foreach (var emitsource in sources)
                {
                    var source = emitsource.Odor;
                    var dist = Vector2.Distance(transform.position, v.transform.position);
                    _ps.Add((dist, source));
                }
            }
        }

        //取得流體氣體氣味
        var pos = MapManager.Instance.covering.WorldToCell(gameObject.transform.position);
        var range = Sensitivity * 2;

        for (int i = -range; i <= range; i++)
        {
            for (int j = -range; j <= range; j++)
            {
                var fix = new Vector3Int(i, j, 0);
                if (fix.magnitude > range) continue;
                var fluid = MapManager.Instance.covering.GetTile<OdorEffectTile>(pos + fix);
                var gas = MapManager.Instance.gas.GetTile<OdorEffectTile>(pos + fix);
                if (fluid)
                {
                    foreach (var odor in fluid.Odors)
                    {
                        _ps.Add(((range - fix.magnitude) * 0.05f, odor));
                    }
                }
                if (gas)
                {
                    foreach (var odor in gas.Odors)
                    {
                        _ps.Add(((range - fix.magnitude) * 0.05f, odor));
                    }
                }
            }
        }

        //計算Intensity
        foreach (var so in _ps)
        {
            var odor = so.odor;
            _tempIntensity[odor.Odor] += so.distance * so.odor.Intensity;
        }
        Intensity = _tempIntensity;

        //計算Fatigue
        foreach (OdorType ot in Enum.GetValues(typeof(OdorType)))
        {
            if (Intensity[ot] > Fatigue[ot])
            {
                Fatigue[ot] += 0.1f;
            }
            else if (Intensity[ot] < Fatigue[ot])
            {
                Fatigue[ot] -= 0.05f;
            }
        }
    }
    public void RecalculateSense()
    {
        /*
         * Equipment影響
         */
        var head = GetComponent<PlayerInventory>().Head;
        BaseVisionSector = (head?.definition as Head)?.GetSector(head) ?? default;
        Visible = (head?.definition as Head)?.GetVisibleObject(head) ?? default;
        Visible = (head?.definition as Head)?.GetVisibleObject(head) ?? default;
        Sensitivity = (head?.definition as Head)?.GetOlfactorySensitivity(head) * 2 ?? default;

        var revealer = transform.Find("Revealer").GetComponent<FogOfWarRevealer2D>();
        revealer.ViewRadius = GetVisionRadius();
        revealer.ViewAngle = GetVisionAngle();

        CameraController.Instance.SetVisibleLayer(Visible);
    }
}