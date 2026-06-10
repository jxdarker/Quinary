using Destructible2D;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Painter : MonoBehaviour
{
    public LayerMask mask;
    public Vector2 Size;
    public Texture2D AlphaShape;
    private ContactFilter2D _cf;
    private List<RaycastHit2D> _list = new();
    public void Start()
    {
        _cf = new ContactFilter2D();
        _cf.useTriggers = false;
        _cf.layerMask = mask;
    }
    public void FixedUpdate()
    {
        if (Physics2D.Raycast(transform.position, transform.rotation.QuatToDir(90), _cf, _list, 2) != 0)
        {
            var hitInfo = _list.FirstOrDefault(x => x.transform.GetComponent<D2dDestructible>());
            if (hitInfo.transform != null)
            {
                D2dQuinaryUtilities.Paint(hitInfo.transform.GetComponent<D2dDestructible>(), D2dDestructible.PaintType.Cut, hitInfo.point, Size, null, AlphaShape);
                Debug.Log("hit");
                Destroy(this); 
            }
        }
    }
}
