using MoreMountains.Feedbacks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MoreMountains.Tools;
using Destructible2D;

public class MeleeHandler : MonoBehaviour
{
    public void Swing(GameObject SwingFeedback, Sector sector, float SwingSpeed, GameObject actor, ItemStack stack, Action<ItemStack, GameObject, Collider2D> onhit)
    {
        //特效
        var beginrot = transform.rotation.eulerAngles.z - 90;
        var go = Instantiate(SwingFeedback, actor.transform.position, Quaternion.Euler(0,0, beginrot), actor.transform);

        var rotfeedback = go.GetComponent<MMF_Player>().GetFeedbackOfType<MMF_Rotation>();
        rotfeedback.RemapCurveZero = - sector.Angle / 2f;
        rotfeedback.RemapCurveOne = sector.Angle / 2f;
        rotfeedback.AnimateRotationDuration = 0.25f / SwingSpeed;

        var pausefeedback = go.GetComponent<MMF_Player>().GetFeedbackOfType<MMF_Pause>();
        pausefeedback.PauseDuration = 0.25f / SwingSpeed + 0.2f;

        var ps = go.GetComponent<ParticleSystem>();
        var sp = ps.shape;
        sp.position = new Vector3(0, sector.Radius - 0.5f, 0);
        sp.scale = new Vector3(0, 1, 0);

        //傷害
        var direction = Vector2Extension.DegToVec(actor.transform.rotation.eulerAngles.z);
        List<Collider2D> inCircle = new();
        Physics2D.OverlapCircle(actor.transform.position, sector.Radius, PhysicsUtilities.DontUseTrigger, inCircle); 
        var inAngle = inCircle.Where(x => Vector2.Angle(direction, x.transform.position - actor.transform.position) < sector.Angle / 2);

        foreach (var c in inAngle)
        {
            if (c.gameObject != actor) onhit(stack, actor, c);
        }

    }
    public void Punch(GameObject PunchFeedback, float PunchSpeed, GameObject actor, ItemStack stack, Action<ItemStack, GameObject, Collider2D> onhit)
    {
        float width = 1f;
        float length = 2f;
        float angle = actor.transform.rotation.QuatToRotZ() - 90;
        //特效
        var go = Instantiate(PunchFeedback, (Vector2)transform.position + actor.transform.rotation.QuatToDir() * length, transform.rotation);

        //傷害
        List<Collider2D> inBox = new();
        Physics2D.OverlapBox((Vector2)actor.transform.position + new Vector2(0, length/2).MMRotate(angle), new Vector2(width, length), actor.transform.rotation.QuatToRotZ() - 90, PhysicsUtilities.DontUseTrigger, inBox);

        foreach (var c in inBox)
        {
            if (c.gameObject != actor) onhit(stack, actor, c);
        }
    }
    public void Kick()
    {

    }
    public static MeleeHandler Get(GameObject go)
    {
        return go.transform.Find("MeleeHandler").GetComponent<MeleeHandler>();
    }
}
