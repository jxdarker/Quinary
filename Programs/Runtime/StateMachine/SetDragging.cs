using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class SetDragging : FsmStateAction
    {
        private DistanceJoint2D joint;
        public override void Reset()
        {
            joint = null;
        }

        public override void OnEnter()
        {
            if (joint)
            {
                GameObject.Destroy(joint);
            }
            else
            {
                joint = Owner.AddComponent<DistanceJoint2D>();
                joint.distance = 0.005f;
                joint.enableCollision = true;
                joint.breakForce = 150;
                joint.anchor = Owner.transform.worldToLocalMatrix.MultiplyPoint(Owner.GetComponent<Collider2D>().ClosestPoint(GameManager.Instance.Player.transform.position));
                joint.connectedBody = GameManager.Instance.Player.GetComponent<Rigidbody2D>();
                Debug.Log(GameManager.Instance.Player.GetComponent<Rigidbody2D>());
                joint.breakAction = JointBreakAction2D.Destroy;
            }
            Finish();
        }
    }
}