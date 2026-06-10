using UnityEngine;

public class ActionAnimationEvent : StateMachineBehaviour
{
    public ItemStack Stack;
    public IDashable Dashable;

    public void SetupDashInfo(ItemStack Stack, IDashable Dashable)
    {
        this.Stack = Stack;
        this.Dashable = Dashable;
    }

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.IsName("Bash"))
        {
            Dashable.OnDashFrame(Stack, animator.gameObject);
        }
    }
}
