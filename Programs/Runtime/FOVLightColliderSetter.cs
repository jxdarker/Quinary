using FOW;
using FunkyCode;
using UnityEngine;
using System.Linq;
public class FOVLightColliderSetter : MonoBehaviour
{
    public PolygonCollider2D pc2;
    public FogOfWarRevealerEntity fowre;
    public LightCollider2D lc2;
    public void Update()
    {
        pc2.points = fowre.ViewPoints.Where(x => x.DidHit).Select(x => (Vector2)x.Point).ToArray();
        lc2.Initialize();
    }
}
