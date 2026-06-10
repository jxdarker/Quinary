using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class SendHeardEvent : FsmStateAction
    {
        public FsmVector3 pos;
        public FsmFloat radius;

        public override void Reset()
        {
            pos = Vector3.zero;
            radius = 10;
        }

        public override void OnEnter()
        {
            foreach (var entity in Physics2D.OverlapCircleAll(Owner.transform.position, radius.Value, LayerMask.GetMask("Entity")))
            {
                var es = entity.GetComponent<EntitySense>();
                if (es)
                {
                    Debug.Log("heard", entity.gameObject);
                    es.CauseHeard(pos.Value);
                }
            }
            Finish();
        }
    }
}